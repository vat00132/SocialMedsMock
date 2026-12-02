using SocialMedsMock.Models;
using System.Collections.Generic;

namespace SocialMedsMock.Services
{
    public static class MockDataFactory
    {
        public static AuthResponse GetAuthResponse() => new AuthResponse
        {
            // JWT, подписанный хардкодным ключом мока (см. MockJwt.SigningKey)
            AccessToken = MockJwt.GenerateToken(),
            TokenType = "Bearer"
        };

        public static RecipientSearchResponse GetRecipientSearchResponse() => new RecipientSearchResponse
        {
            Applications = new List<Application>
            {
                new Application
                {
                    ApplicationId = "03900000-0003-7000-8000-000000000003",
                    Remaining = "15000.00",
                    Recipes = new List<Recipe>
                    {
                        new Recipe
                        {
                            RecipeId = "03900000-0003-7000-8000-000000000003",
                            MedsFull = "Аспирин 500мг №10 табл.",
                            MedsPars = new MedsPars
                            {
                                Mnn = "Ацетилсалициловая кислота",
                                Dose = "500 мг",
                                LekForma = "таблетки"
                            },
                            Sales = new List<SaleInfo>
                            {
                                new SaleInfo
                                {
                                    PharmacistId = "pharmacist-001",
                                    CashDeskId = "cash-001",
                                    TotalAmount = "500.00",
                                    Comment = "Отпущено 1 упаковка",
                                    CreatedAt = "2026-11-19T16:34:00.000+11:00"
                                }
                            },
                            RecDate = "2026-11-01",
                            RecExpperiod = "2026-12-01"
                        }
                    }
                }
            },
            PharmacyInfo = new PharmacyInfo
            {
                PharmacyId = "pharm-001",
                PharmacistId = "pharmacist-001",
                CashDeskId = "cash-001"
            }
        };

        public static HoldsResponse GetHoldsResponse() => new HoldsResponse
        {
            Holds = new List<Hold>
            {
                new Hold
                {
                    Id = "03900000-0003-7000-8000-000000000003",
                    ApplicationId = "03900000-0003-7000-8000-000000000003",
                    Amount = "5000.00",
                    Status = "DOC_PENDING",
                    ExpiresAt = "2026-11-19T16:34:00.000+11:00"
                }
            },
            RemainingLimit = "10000.00"
        };

        public static CreateHoldResponse GetCreateHoldResponse() => new CreateHoldResponse
        {
            Id = "03900000-0003-7000-8000-000000000003",
            ApplicationId = "03900000-0003-7000-8000-000000000003",
            Amount = "5000.00",
            Status = "DOC_PENDING",
            ExpiresAt = "2026-11-19T16:34:00.000+11:00",
            RemainingLimit = "10000.00"
        };

        public static ReverseHoldResponse GetReverseHoldResponse() => new ReverseHoldResponse
        {
            ApplicationId = "03900000-0003-7000-8000-000000000003",
            Status = "DOC_CANCELED",
            RemainingLimit = "15000.00"
        };

        public static CaptureHoldResponse GetCaptureHoldResponse() => new CaptureHoldResponse
        {
            RecipeId = "03900000-0003-7000-8000-000000000003",
            ApplicationId = "03900000-0003-7000-8000-000000000003",
            RemainingLimit = "10000.00",
            RecipeStatus = "FULFILLED"
        };

        public static JournalResponse GetJournalResponse() => new JournalResponse
        {
            TotalSum = "15250.00",
            TotalCount = 42,
            Items = new List<JournalItem>
            {
                new JournalItem
                {
                    ChequeId = "cheque-123",
                    RecipeId = "03900000-0003-7000-8000-000000000003",
                    Hashpan = "a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6q7r8s9t0",
                    SoldMedsFull = "Аспирин 500мг №10 табл.",
                    TotalAmount = "500.00",
                    PharmacistId = "pharmacist-001",
                    PartialSaleComment = "Отпущено 2 упаковки из 5",
                    CreatedAt = "2026-11-19T16:34:00.000+11:00"
                }
            }
        };
    }
}
