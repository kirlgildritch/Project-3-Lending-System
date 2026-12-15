using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace LendingSystem.Data
{
    public class LoanProductRepository : ILoanProductRepository
    {
        public List<LoanProduct> GetAll()
        {
            List<LoanProduct> loanProducts = new List<LoanProduct>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        LoanProductId,
                        ProductName,
                        InterestRate,
                        InterestType,
                        InterestMethod,
                        ServiceCharge,
                        MinimumAmount,
                        MaximumAmount,
                        GracePeriodDays,
                        PenaltyRate,
                        IsActive,
                        RequiresCollateral,
                        CollateralDescription
                    FROM LoanProducts
                    WHERE IsActive = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LoanProduct loanProduct = new LoanProduct
                            {
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                ProductName = reader["ProductName"].ToString(),
                                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                                InterestType = reader["InterestType"].ToString(),
                                InterestMethod = reader["InterestMethod"].ToString(),
                                ServiceCharge = Convert.ToDecimal(reader["ServiceCharge"]),
                                MinimumAmount = Convert.ToDecimal(reader["MinimumAmount"]),
                                MaximumAmount = Convert.ToDecimal(reader["MaximumAmount"]),
                                GracePeriodDays = Convert.ToInt32(reader["GracePeriodDays"]),
                                PenaltyRate = Convert.ToDecimal(reader["PenaltyRate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                RequiresCollateral = Convert.ToBoolean(reader["RequiresCollateral"]),
                                CollateralDescription = reader["CollateralDescription"] == DBNull.Value
                                    ? null
                                    : reader["CollateralDescription"].ToString()
                            };

                            loanProducts.Add(loanProduct);
                        }
                    }
                }
            }

            return loanProducts;
        }

        public LoanProduct GetById(int loanProductId)
        {
            LoanProduct loanProduct = null;

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        LoanProductId,
                        ProductName,
                        InterestRate,
                        InterestType,
                        InterestMethod,
                        ServiceCharge,
                        MinimumAmount,
                        MaximumAmount,
                        GracePeriodDays,
                        PenaltyRate,
                        IsActive,
                        RequiresCollateral,
                        CollateralDescription
                    FROM LoanProducts
                    WHERE LoanProductId = @LoanProductId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            loanProduct = new LoanProduct
                            {
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                ProductName = reader["ProductName"].ToString(),
                                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                                InterestType = reader["InterestType"].ToString(),
                                InterestMethod = reader["InterestMethod"].ToString(),
                                ServiceCharge = Convert.ToDecimal(reader["ServiceCharge"]),
                                MinimumAmount = Convert.ToDecimal(reader["MinimumAmount"]),
                                MaximumAmount = Convert.ToDecimal(reader["MaximumAmount"]),
                                GracePeriodDays = Convert.ToInt32(reader["GracePeriodDays"]),
                                PenaltyRate = Convert.ToDecimal(reader["PenaltyRate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                RequiresCollateral = Convert.ToBoolean(reader["RequiresCollateral"]),
                                CollateralDescription = reader["CollateralDescription"] == DBNull.Value
                                    ? null
                                    : reader["CollateralDescription"].ToString()
                            };
                        }
                    }
                }
            }

            return loanProduct;
        }

        public void Add(LoanProduct loanProduct)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO LoanProducts
                    (
                        ProductName,
                        InterestRate,
                        InterestType,
                        InterestMethod,
                        ServiceCharge,
                        MinimumAmount,
                        MaximumAmount,
                        GracePeriodDays,
                        PenaltyRate,
                        IsActive,
                        RequiresCollateral,
                        CollateralDescription
                    )
                    VALUES
                    (
                        @ProductName,
                        @InterestRate,
                        @InterestType,
                        @InterestMethod,
                        @ServiceCharge,
                        @MinimumAmount,
                        @MaximumAmount,
                        @GracePeriodDays,
                        @PenaltyRate,
                        @IsActive,
                        @RequiresCollateral,
                        @CollateralDescription
                    );
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";


                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = loanProduct.ProductName;

                    command.Parameters.Add("@InterestRate", SqlDbType.Decimal).Value = loanProduct.InterestRate;
                    command.Parameters["@InterestRate"].Precision = 9;
                    command.Parameters["@InterestRate"].Scale = 4;

                    command.Parameters.Add("@InterestType", SqlDbType.NVarChar, 20).Value = loanProduct.InterestType;
                    command.Parameters.Add("@InterestMethod", SqlDbType.NVarChar, 30).Value = loanProduct.InterestMethod;

                    command.Parameters.Add("@ServiceCharge", SqlDbType.Decimal).Value = loanProduct.ServiceCharge;
                    command.Parameters["@ServiceCharge"].Precision = 18;
                    command.Parameters["@ServiceCharge"].Scale = 2;

                    command.Parameters.Add("@MinimumAmount", SqlDbType.Decimal).Value = loanProduct.MinimumAmount;
                    command.Parameters["@MinimumAmount"].Precision = 18;
                    command.Parameters["@MinimumAmount"].Scale = 2;

                    command.Parameters.Add("@MaximumAmount", SqlDbType.Decimal).Value = loanProduct.MaximumAmount;
                    command.Parameters["@MaximumAmount"].Precision = 18;
                    command.Parameters["@MaximumAmount"].Scale = 2;

                    command.Parameters.Add("@GracePeriodDays", SqlDbType.Int).Value = loanProduct.GracePeriodDays;

                    command.Parameters.Add("@PenaltyRate", SqlDbType.Decimal).Value = loanProduct.PenaltyRate;
                    command.Parameters["@PenaltyRate"].Precision = 9;
                    command.Parameters["@PenaltyRate"].Scale = 4;

                    command.Parameters.Add("@IsActive", SqlDbType.Bit)
    .Value = loanProduct.IsActive;

                    command.Parameters.Add("@RequiresCollateral", SqlDbType.Bit).Value = loanProduct.RequiresCollateral;

                    command.Parameters.Add("@CollateralDescription", SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(loanProduct.CollateralDescription)
                            ? (object)DBNull.Value
                            : loanProduct.CollateralDescription;

                    connection.Open();

                    loanProduct.LoanProductId =
                        AuditWriter.Product.Insert(command, "Create product");
                }
            }
        }

        public void Update(LoanProduct loanProduct)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE LoanProducts
                    SET
                        ProductName = @ProductName,
                        InterestRate = @InterestRate,
                        InterestType = @InterestType,
                        InterestMethod = @InterestMethod,
                        ServiceCharge = @ServiceCharge,
                        MinimumAmount = @MinimumAmount,
                        MaximumAmount = @MaximumAmount,
                        GracePeriodDays = @GracePeriodDays,
                        PenaltyRate = @PenaltyRate,
                        RequiresCollateral = @RequiresCollateral,
                        CollateralDescription = @CollateralDescription
                    WHERE LoanProductId = @LoanProductId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProduct.LoanProductId;

                    command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = loanProduct.ProductName;

                    command.Parameters.Add("@InterestRate", SqlDbType.Decimal).Value = loanProduct.InterestRate;
                    command.Parameters["@InterestRate"].Precision = 9;
                    command.Parameters["@InterestRate"].Scale = 4;

                    command.Parameters.Add("@InterestType", SqlDbType.NVarChar, 20).Value = loanProduct.InterestType;
                    command.Parameters.Add("@InterestMethod", SqlDbType.NVarChar, 30).Value = loanProduct.InterestMethod;

                    command.Parameters.Add("@ServiceCharge", SqlDbType.Decimal).Value = loanProduct.ServiceCharge;
                    command.Parameters["@ServiceCharge"].Precision = 18;
                    command.Parameters["@ServiceCharge"].Scale = 2;

                    command.Parameters.Add("@MinimumAmount", SqlDbType.Decimal).Value = loanProduct.MinimumAmount;
                    command.Parameters["@MinimumAmount"].Precision = 18;
                    command.Parameters["@MinimumAmount"].Scale = 2;

                    command.Parameters.Add("@MaximumAmount", SqlDbType.Decimal).Value = loanProduct.MaximumAmount;
                    command.Parameters["@MaximumAmount"].Precision = 18;
                    command.Parameters["@MaximumAmount"].Scale = 2;

                    command.Parameters.Add("@GracePeriodDays", SqlDbType.Int).Value = loanProduct.GracePeriodDays;

                    command.Parameters.Add("@PenaltyRate", SqlDbType.Decimal).Value = loanProduct.PenaltyRate;
                    command.Parameters["@PenaltyRate"].Precision = 9;
                    command.Parameters["@PenaltyRate"].Scale = 4;

                    command.Parameters.Add("@RequiresCollateral", SqlDbType.Bit).Value = loanProduct.RequiresCollateral;

                    command.Parameters.Add("@CollateralDescription", SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(loanProduct.CollateralDescription)
                            ? (object)DBNull.Value
                            : loanProduct.CollateralDescription;

                    connection.Open();
                    AuditWriter.Product.Change(command, "Update product", loanProduct.LoanProductId);
                }
            }
        }


        public void Deactivate(int loanProductId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE LoanProducts
                    SET IsActive = 0
                    WHERE LoanProductId = @LoanProductId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;

                    connection.Open();
                    AuditWriter.Product.Change(command, "Deactivate product", loanProductId);
                }
            }
        }

        public void Activate(int loanProductId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE LoanProducts
                    SET IsActive = 1
                    WHERE LoanProductId = @LoanProductId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;

                    connection.Open();
                    AuditWriter.Product.Change(command, "Activate product", loanProductId);
                }
            }
        }


        public List<LoanProduct> SearchByName(string name, bool isActive)
        {
            List<LoanProduct> loanProducts = new List<LoanProduct>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        LoanProductId,
                        ProductName,
                        InterestRate,
                        InterestType,
                        InterestMethod,
                        ServiceCharge,
                        MinimumAmount,
                        MaximumAmount,
                        GracePeriodDays,
                        PenaltyRate,
                        IsActive,
                        RequiresCollateral,
                        CollateralDescription
                    FROM LoanProducts
                    WHERE ProductName LIKE @Name
                    AND IsActive = @IsActive";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = "%" + name + "%";
                    command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LoanProduct loanProduct = new LoanProduct
                            {
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                ProductName = reader["ProductName"].ToString(),
                                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                                InterestType = reader["InterestType"].ToString(),
                                InterestMethod = reader["InterestMethod"].ToString(),
                                ServiceCharge = Convert.ToDecimal(reader["ServiceCharge"]),
                                MinimumAmount = Convert.ToDecimal(reader["MinimumAmount"]),
                                MaximumAmount = Convert.ToDecimal(reader["MaximumAmount"]),
                                GracePeriodDays = Convert.ToInt32(reader["GracePeriodDays"]),
                                PenaltyRate = Convert.ToDecimal(reader["PenaltyRate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                RequiresCollateral = Convert.ToBoolean(reader["RequiresCollateral"]),
                                CollateralDescription = reader["CollateralDescription"] == DBNull.Value
                                    ? null
                                    : reader["CollateralDescription"].ToString()
                            };

                            loanProducts.Add(loanProduct);
                        }
                    }
                }
            }

            return loanProducts;
        }

        public bool ProductNameExists(string productName)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT COUNT(1)
                    FROM LoanProducts
                    WHERE ProductName = @ProductName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = productName;

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }
        public bool ProductNameExists(string productName, int excludeLoanProductId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT COUNT(1)
                    FROM LoanProducts
                    WHERE ProductName = @ProductName
                    AND LoanProductId != @LoanProductId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = productName;

                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = excludeLoanProductId;

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }



        public List<LoanProduct> GetByStatus(bool isActive)
        {
            List<LoanProduct> loanProducts = new List<LoanProduct>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        LoanProductId,
                        ProductName,
                        InterestRate,
                        InterestType,
                        InterestMethod,
                        ServiceCharge,
                        MinimumAmount,
                        MaximumAmount,
                        GracePeriodDays,
                        PenaltyRate,
                        IsActive,
                        RequiresCollateral,
                        CollateralDescription
                    FROM LoanProducts
                    WHERE IsActive = @IsActive";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LoanProduct loanProduct = new LoanProduct
                            {
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                ProductName = reader["ProductName"].ToString(),
                                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                                InterestType = reader["InterestType"].ToString(),
                                InterestMethod = reader["InterestMethod"].ToString(),
                                ServiceCharge = Convert.ToDecimal(reader["ServiceCharge"]),
                                MinimumAmount = Convert.ToDecimal(reader["MinimumAmount"]),
                                MaximumAmount = Convert.ToDecimal(reader["MaximumAmount"]),
                                GracePeriodDays = Convert.ToInt32(reader["GracePeriodDays"]),
                                PenaltyRate = Convert.ToDecimal(reader["PenaltyRate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                RequiresCollateral = Convert.ToBoolean(reader["RequiresCollateral"]),
                                CollateralDescription = reader["CollateralDescription"] == DBNull.Value
                                    ? null
                                    : reader["CollateralDescription"].ToString()
                            };

                            loanProducts.Add(loanProduct);
                        }
                    }
                }
            }

            return loanProducts;
        }


        public List<LoanProductTerm> GetTermsByProductId(int loanProductId)
        {
            List<LoanProductTerm> terms = new List<LoanProductTerm>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                LoanProductTermId,
                LoanProductId,
                TermMonths
            FROM LoanProductTerms
            WHERE LoanProductId = @LoanProductId
            ORDER BY TermMonths";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LoanProductTerm term = new LoanProductTerm
                            {
                                LoanProductTermId = Convert.ToInt32(reader["LoanProductTermId"]),
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                TermMonths = Convert.ToInt32(reader["TermMonths"])
                            };

                            terms.Add(term);
                        }
                    }
                }
            }

            return terms;
        }

        public LoanProductTerm GetTermById(int loanProductTermId)
        {
            LoanProductTerm term = null;

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT LoanProductTermId, LoanProductId, TermMonths
                    FROM LoanProductTerms
                    WHERE LoanProductTermId = @LoanProductTermId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductTermId", SqlDbType.Int)
                        .Value = loanProductTermId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            term = new LoanProductTerm
                            {
                                LoanProductTermId = Convert.ToInt32(reader["LoanProductTermId"]),
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                TermMonths = Convert.ToInt32(reader["TermMonths"])
                            };
                        }
                    }
                }
            }

            return term;
        }

        public void AddTerm(LoanProductTerm term)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            INSERT INTO LoanProductTerms
                (LoanProductId, TermMonths)
            OUTPUT INSERTED.LoanProductTermId
            VALUES
                (@LoanProductId, @TermMonths)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = term.LoanProductId;
                    command.Parameters.Add("@TermMonths", SqlDbType.Int).Value = term.TermMonths;

                    connection.Open();
                    AuditWriter.Term.Insert(command, "Add term");
                }
            }
        }
        public void UpdateTerm(LoanProductTerm term)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            UPDATE LoanProductTerms
            SET TermMonths = @TermMonths
            WHERE LoanProductTermId = @LoanProductTermId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@TermMonths", SqlDbType.Int).Value = term.TermMonths;
                    command.Parameters.Add("@LoanProductTermId", SqlDbType.Int).Value = term.LoanProductTermId;

                    connection.Open();
                    AuditWriter.Term.Change(command, "Update term", term.LoanProductTermId);
                }
            }
        }

        public void DeleteTerm(int loanProductTermId)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                DELETE FROM LoanProductTerms
                WHERE LoanProductTermId = @LoanProductTermId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@LoanProductTermId", SqlDbType.Int)
                            .Value = loanProductTermId;

                        connection.Open();
                        AuditWriter.Term.Change(command, "Delete term", loanProductTermId);
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException(
                    "This loan term cannot be deleted because it is already in use.",
                    ex);
            }
        }

        public bool TermExists(int loanProductId, int termMonths)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT COUNT(*)
            FROM LoanProductTerms
            WHERE LoanProductId = @LoanProductId
              AND TermMonths = @TermMonths";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;
                    command.Parameters.Add("@TermMonths", SqlDbType.Int).Value = termMonths;

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        public bool TermExists(int loanProductId, int termMonths, int excludeLoanProductTermId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT COUNT(*)
            FROM LoanProductTerms
            WHERE LoanProductId = @LoanProductId
              AND TermMonths = @TermMonths
              AND LoanProductTermId <> @ExcludeLoanProductTermId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;
                    command.Parameters.Add("@TermMonths", SqlDbType.Int).Value = termMonths;
                    command.Parameters.Add("@ExcludeLoanProductTermId", SqlDbType.Int).Value = excludeLoanProductTermId;

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }


    }
}
