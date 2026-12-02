$ErrorActionPreference = 'Stop'

# Read-only schema export from the existing local LendingSystemDB database.
$connectionString = 'Server=localhost;Database=LendingSystemDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;'
$connection = [System.Data.SqlClient.SqlConnection]::new($connectionString)
$connection.Open()

function Get-DataTable([string]$query) {
    $command = $connection.CreateCommand()
    $command.CommandText = $query
    $adapter = [System.Data.SqlClient.SqlDataAdapter]::new($command)
    $table = [System.Data.DataTable]::new()
    [void]$adapter.Fill($table)
    return ,$table
}

function Quote-Name([string]$name) { '[' + $name.Replace(']', ']]') + ']' }

try {
    $tables = Get-DataTable "SELECT s.name AS SchemaName,t.name AS TableName FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE t.is_ms_shipped=0 ORDER BY s.name,t.name"
    $columns = Get-DataTable "SELECT s.name AS SchemaName,t.name AS TableName,c.column_id,c.name AS ColumnName,ty.name AS TypeName,c.max_length,c.precision,c.scale,c.is_nullable,ic.seed_value,ic.increment_value,dc.name AS DefaultName,dc.definition AS DefaultDefinition FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id JOIN sys.columns c ON c.object_id=t.object_id JOIN sys.types ty ON ty.user_type_id=c.user_type_id LEFT JOIN sys.identity_columns ic ON ic.object_id=c.object_id AND ic.column_id=c.column_id LEFT JOIN sys.default_constraints dc ON dc.parent_object_id=t.object_id AND dc.parent_column_id=c.column_id WHERE t.is_ms_shipped=0 ORDER BY s.name,t.name,c.column_id"
    $keys = Get-DataTable "SELECT s.name AS SchemaName,t.name AS TableName,k.name AS ConstraintName,k.type AS KeyType,ic.key_ordinal,c.name AS ColumnName,i.type_desc FROM sys.key_constraints k JOIN sys.tables t ON t.object_id=k.parent_object_id JOIN sys.schemas s ON s.schema_id=t.schema_id JOIN sys.indexes i ON i.object_id=t.object_id AND i.index_id=k.unique_index_id JOIN sys.index_columns ic ON ic.object_id=t.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 JOIN sys.columns c ON c.object_id=t.object_id AND c.column_id=ic.column_id ORDER BY s.name,t.name,k.name,ic.key_ordinal"
    $checks = Get-DataTable "SELECT s.name AS SchemaName,t.name AS TableName,cc.name AS ConstraintName,cc.definition,cc.is_disabled,cc.is_not_trusted FROM sys.check_constraints cc JOIN sys.tables t ON t.object_id=cc.parent_object_id JOIN sys.schemas s ON s.schema_id=t.schema_id ORDER BY s.name,t.name,cc.name"
    $foreignKeys = Get-DataTable "SELECT fk.name AS ConstraintName,sp.name AS ParentSchema,tp.name AS ParentTable,sr.name AS RefSchema,tr.name AS RefTable,fkc.constraint_column_id,cp.name AS ParentColumn,cr.name AS RefColumn,fk.delete_referential_action_desc,fk.update_referential_action_desc,fk.is_disabled,fk.is_not_trusted FROM sys.foreign_keys fk JOIN sys.tables tp ON tp.object_id=fk.parent_object_id JOIN sys.schemas sp ON sp.schema_id=tp.schema_id JOIN sys.tables tr ON tr.object_id=fk.referenced_object_id JOIN sys.schemas sr ON sr.schema_id=tr.schema_id JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id=fk.object_id JOIN sys.columns cp ON cp.object_id=tp.object_id AND cp.column_id=fkc.parent_column_id JOIN sys.columns cr ON cr.object_id=tr.object_id AND cr.column_id=fkc.referenced_column_id ORDER BY sp.name,tp.name,fk.name,fkc.constraint_column_id"
    $indexes = Get-DataTable "SELECT s.name AS SchemaName,t.name AS TableName,i.name AS IndexName,i.type_desc,i.is_unique,i.has_filter,i.filter_definition,ic.key_ordinal,ic.is_included_column,ic.index_column_id,c.name AS ColumnName FROM sys.indexes i JOIN sys.tables t ON t.object_id=i.object_id JOIN sys.schemas s ON s.schema_id=t.schema_id JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=t.object_id AND c.column_id=ic.column_id WHERE i.index_id>0 AND i.is_hypothetical=0 AND i.is_primary_key=0 AND i.is_unique_constraint=0 ORDER BY s.name,t.name,i.name,ic.is_included_column,ic.key_ordinal,ic.index_column_id"

    $lines = [System.Collections.Generic.List[string]]::new()
    $lines.Add('-- Reconstructed from the existing LendingSystemDB schema on the local SQL Server instance.')
    $lines.Add('-- Schema only; existing database data is not included.')
    $lines.Add("IF DB_ID(N'LendingSystemDB') IS NULL CREATE DATABASE [LendingSystemDB];")
    $lines.Add('GO'); $lines.Add('USE [LendingSystemDB];'); $lines.Add('GO'); $lines.Add('')

    foreach ($table in $tables.Rows) {
        $qualified = (Quote-Name $table.SchemaName) + '.' + (Quote-Name $table.TableName)
        $lines.Add("CREATE TABLE $qualified (")
        $tableColumns = @($columns.Rows | Where-Object { $_.SchemaName -eq $table.SchemaName -and $_.TableName -eq $table.TableName })
        for ($i = 0; $i -lt $tableColumns.Count; $i++) {
            $column = $tableColumns[$i]
            $type = [string]$column.TypeName
            if ($type -in @('nvarchar','nchar')) { $length = if ($column.max_length -eq -1) { 'max' } else { [string]([int]$column.max_length / 2) }; $type += "($length)" }
            elseif ($type -in @('varchar','char','varbinary','binary')) { $length = if ($column.max_length -eq -1) { 'max' } else { [string]$column.max_length }; $type += "($length)" }
            elseif ($type -in @('decimal','numeric')) { $type += "($($column.precision),$($column.scale))" }
            elseif ($type -in @('datetime2','datetimeoffset','time')) { $type += "($($column.scale))" }
            $definition = '    ' + (Quote-Name $column.ColumnName) + ' ' + $type
            if ($column.seed_value -ne [DBNull]::Value) { $definition += " IDENTITY($($column.seed_value),$($column.increment_value))" }
            if (-not [string]::IsNullOrWhiteSpace([string]$column.DefaultDefinition)) { $definition += ' CONSTRAINT ' + (Quote-Name $column.DefaultName) + ' DEFAULT ' + $column.DefaultDefinition }
            $definition += if ($column.is_nullable) { ' NULL' } else { ' NOT NULL' }
            if ($i -lt $tableColumns.Count - 1) { $definition += ',' }
            $lines.Add($definition)
        }
        $lines.Add(');'); $lines.Add('GO'); $lines.Add('')
    }

    foreach ($group in ($keys.Rows | Group-Object SchemaName,TableName,ConstraintName)) {
        $rows = @($group.Group); $first = $rows[0]
        $kind = if ($first.KeyType -eq 'PK') { 'PRIMARY KEY' } else { 'UNIQUE' }
        $cluster = if ($first.type_desc -eq 'CLUSTERED') { 'CLUSTERED' } else { 'NONCLUSTERED' }
        $keyColumns = (($rows | Sort-Object key_ordinal | ForEach-Object { Quote-Name $_.ColumnName }) -join ', ')
        $lines.Add('ALTER TABLE ' + (Quote-Name $first.SchemaName) + '.' + (Quote-Name $first.TableName) + ' ADD CONSTRAINT ' + (Quote-Name $first.ConstraintName) + " $kind $cluster ($keyColumns);")
        $lines.Add('GO')
    }
    foreach ($check in $checks.Rows) {
        $prefix = if ($check.is_not_trusted -or $check.is_disabled) { ' WITH NOCHECK' } else { '' }
        $lines.Add('ALTER TABLE ' + (Quote-Name $check.SchemaName) + '.' + (Quote-Name $check.TableName) + $prefix + ' ADD CONSTRAINT ' + (Quote-Name $check.ConstraintName) + ' CHECK ' + $check.definition + ';')
        if ($check.is_disabled) { $lines.Add('ALTER TABLE ' + (Quote-Name $check.SchemaName) + '.' + (Quote-Name $check.TableName) + ' NOCHECK CONSTRAINT ' + (Quote-Name $check.ConstraintName) + ';') }
        $lines.Add('GO')
    }
    foreach ($group in ($foreignKeys.Rows | Group-Object ParentSchema,ParentTable,ConstraintName)) {
        $rows = @($group.Group); $first = $rows[0]
        $from = (($rows | Sort-Object constraint_column_id | ForEach-Object { Quote-Name $_.ParentColumn }) -join ', ')
        $to = (($rows | Sort-Object constraint_column_id | ForEach-Object { Quote-Name $_.RefColumn }) -join ', ')
        $line = 'ALTER TABLE ' + (Quote-Name $first.ParentSchema) + '.' + (Quote-Name $first.ParentTable)
        if ($first.is_not_trusted -or $first.is_disabled) { $line += ' WITH NOCHECK' }
        $line += ' ADD CONSTRAINT ' + (Quote-Name $first.ConstraintName) + ' FOREIGN KEY (' + $from + ') REFERENCES ' + (Quote-Name $first.RefSchema) + '.' + (Quote-Name $first.RefTable) + ' (' + $to + ')'
        if ($first.delete_referential_action_desc -ne 'NO_ACTION') { $line += ' ON DELETE ' + ($first.delete_referential_action_desc -replace '_',' ') }
        if ($first.update_referential_action_desc -ne 'NO_ACTION') { $line += ' ON UPDATE ' + ($first.update_referential_action_desc -replace '_',' ') }
        $lines.Add($line + ';')
        if ($first.is_disabled) { $lines.Add('ALTER TABLE ' + (Quote-Name $first.ParentSchema) + '.' + (Quote-Name $first.ParentTable) + ' NOCHECK CONSTRAINT ' + (Quote-Name $first.ConstraintName) + ';') }
        $lines.Add('GO')
    }
    foreach ($group in ($indexes.Rows | Group-Object SchemaName,TableName,IndexName)) {
        $rows = @($group.Group); $first = $rows[0]
        $keysText = (($rows | Where-Object { -not $_.is_included_column } | Sort-Object key_ordinal | ForEach-Object { Quote-Name $_.ColumnName }) -join ', ')
        $included = (($rows | Where-Object { $_.is_included_column } | Sort-Object index_column_id | ForEach-Object { Quote-Name $_.ColumnName }) -join ', ')
        $unique = if ($first.is_unique) { 'UNIQUE ' } else { '' }
        $storage = if ($first.type_desc -eq 'CLUSTERED') { 'CLUSTERED' } else { 'NONCLUSTERED' }
        $line = 'CREATE ' + $unique + $storage + ' INDEX ' + (Quote-Name $first.IndexName) + ' ON ' + (Quote-Name $first.SchemaName) + '.' + (Quote-Name $first.TableName) + ' (' + $keysText + ')'
        if ($included) { $line += ' INCLUDE (' + $included + ')' }
        if ($first.has_filter) { $line += ' WHERE ' + $first.filter_definition }
        $lines.Add($line + ';'); $lines.Add('GO')
    }

    $outputPath = Join-Path $PSScriptRoot 'LendingSystemDB.Schema.sql'
    [System.IO.File]::WriteAllLines($outputPath, $lines, [System.Text.UTF8Encoding]::new($false))
    Write-Output "Wrote $outputPath; tables=$($tables.Rows.Count), columns=$($columns.Rows.Count), foreign keys=$((@($foreignKeys.Rows | Select-Object ConstraintName -Unique)).Count), checks=$($checks.Rows.Count)."
}
finally { $connection.Dispose() }
