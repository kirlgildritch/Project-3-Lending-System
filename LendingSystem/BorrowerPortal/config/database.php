<?php

function getConnection(): PDO
{
    $server = "localhost";
    $database = "LendingSystemDB";

    return new PDO(
        "sqlsrv:Server=$server;Database=$database;Encrypt=true;TrustServerCertificate=true",
        null,
        null,
        [
            PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION
        ]
    );
}