using System.Collections.Generic;

namespace SocialMedsMock.Models
{
    // --- Auth ---
    /// <summary>Запрос аутентификации кассы/аптеки</summary>
    public class AuthRequest
    {
        /// <summary>Логин (id-филиала.id-кассы)</summary>
        public string Login { get; set; }

        /// <summary>Пароль</summary>
        public string Password { get; set; }

        /// <summary>Идентификаторы аптеки</summary>
        public PharmacyInfo PharmacyInfo { get; set; }
    }

    /// <summary>Ответ с JWT-токеном</summary>
    public class AuthResponse
    {
        /// <summary>JWT токен для авторизации запросов</summary>
        public string AccessToken { get; set; }

        /// <summary>Тип токена</summary>
        public string TokenType { get; set; }
    }

    // --- Recipient Search ---
    /// <summary>Запрос поиска эл.рецептов по хэшу PAN карты</summary>
    public class RecipientSearchRequest
    {
        /// <summary>Хэш PAN карты (40 hex-символов)</summary>
        public string Hashpan { get; set; }
    }

    /// <summary>Заявки получателя и идентификаторы аптеки</summary>
    public class RecipientSearchResponse
    {
        /// <summary>Список заявок</summary>
        public List<Application> Applications { get; set; }

        /// <summary>Идентификаторы аптеки</summary>
        public PharmacyInfo PharmacyInfo { get; set; }
    }

    /// <summary>Заявка получателя МП</summary>
    public class Application
    {
        /// <summary>ID заявки</summary>
        public string ApplicationId { get; set; }

        /// <summary>Остаток компенсации</summary>
        public string Remaining { get; set; }

        /// <summary>Список активных рецептов в рамках заявки</summary>
        public List<Recipe> Recipes { get; set; }
    }

    /// <summary>Электронный рецепт</summary>
    public class Recipe
    {
        /// <summary>Уникальный ID рецепта</summary>
        public string RecipeId { get; set; }

        /// <summary>Данные о медицинском препарате одной строкой</summary>
        public string MedsFull { get; set; }

        /// <summary>Данные о медицинском препарате по тегам</summary>
        public MedsPars MedsPars { get; set; }

        /// <summary>История продаж по рецепту</summary>
        public List<SaleInfo> Sales { get; set; }

        /// <summary>Дата выписки рецепта (YYYY-MM-DD)</summary>
        public string RecDate { get; set; }

        /// <summary>Срок действия рецепта (YYYY-MM-DD)</summary>
        public string RecExpperiod { get; set; }
    }

    /// <summary>Данные о медицинском препарате по тегам</summary>
    public class MedsPars
    {
        /// <summary>Международное непатентованное наименование</summary>
        public string Mnn { get; set; }

        /// <summary>Дозировка</summary>
        public string Dose { get; set; }

        /// <summary>Лекарственная форма</summary>
        public string LekForma { get; set; }
    }

    /// <summary>Информация о продаже по рецепту</summary>
    public class SaleInfo
    {
        /// <summary>ID провизора</summary>
        public string PharmacistId { get; set; }

        /// <summary>ID кассы</summary>
        public string CashDeskId { get; set; }

        /// <summary>Сумма за покупку лекарств по электронному рецепту</summary>
        public string TotalAmount { get; set; }

        /// <summary>Комментарий провизора</summary>
        public string Comment { get; set; }

        /// <summary>Дата операции</summary>
        public string CreatedAt { get; set; }
    }

    /// <summary>Идентификаторы аптеки</summary>
    public class PharmacyInfo
    {
        /// <summary>ID филиала аптеки</summary>
        public string PharmacyId { get; set; }

        /// <summary>ID провизора</summary>
        public string PharmacistId { get; set; }

        /// <summary>ID кассы</summary>
        public string CashDeskId { get; set; }
    }

    // --- Holds ---
    /// <summary>Активные резервы по заявке и доступный остаток лимита</summary>
    public class HoldsResponse
    {
        /// <summary>Список существующих резервов по данной заявке</summary>
        public List<Hold> Holds { get; set; }

        /// <summary>Доступный остаток</summary>
        public string RemainingLimit { get; set; }
    }

    /// <summary>Резерв-платежный документ</summary>
    public class Hold
    {
        /// <summary>ID существующего резерва-платежного документа</summary>
        public string Id { get; set; }

        /// <summary>ID заявки с резервом</summary>
        public string ApplicationId { get; set; }

        /// <summary>Сумма резерва</summary>
        public string Amount { get; set; }

        /// <summary>Код статуса резервирования</summary>
        public string Status { get; set; }

        /// <summary>Срок жизни резерва</summary>
        public string ExpiresAt { get; set; }
    }

    /// <summary>Запрос резервирования средств</summary>
    public class CreateHoldRequest
    {
        /// <summary>ID заявки</summary>
        public string ApplicationId { get; set; }

        /// <summary>Сумма резервирования в рублях</summary>
        public string Amount { get; set; }
    }

    /// <summary>Результат создания резерва</summary>
    public class CreateHoldResponse
    {
        /// <summary>ID созданного резерва-платежного документа</summary>
        public string Id { get; set; }

        /// <summary>ID заявки с резервом</summary>
        public string ApplicationId { get; set; }

        /// <summary>Сумма резерва</summary>
        public string Amount { get; set; }

        /// <summary>Код статуса резервирования</summary>
        public string Status { get; set; }

        /// <summary>Срок жизни резерва</summary>
        public string ExpiresAt { get; set; }

        /// <summary>Доступный остаток после резервирования</summary>
        public string RemainingLimit { get; set; }
    }

    /// <summary>Результат отмены резерва</summary>
    public class ReverseHoldResponse
    {
        /// <summary>ID заявки с отмененным резервом</summary>
        public string ApplicationId { get; set; }

        /// <summary>Код статуса резерва</summary>
        public string Status { get; set; }

        /// <summary>Доступный остаток после отмены резерва</summary>
        public string RemainingLimit { get; set; }
    }

    /// <summary>Запрос списания зарезервированных средств</summary>
    public class CaptureHoldRequest
    {
        /// <summary>Идентификатор чека/оплаты от платёжной системы аптеки</summary>
        public string ChequeId { get; set; }

        /// <summary>ID заявки с резервом</summary>
        public string ApplicationId { get; set; }

        /// <summary>ID рецепта</summary>
        public string RecipeId { get; set; }

        /// <summary>Комментарий провизора (например: 'Отпущено 2 упаковки из 5')</summary>
        public string PartialSaleComment { get; set; }

        /// <summary>Реквизиты фискального чека</summary>
        public string FiscalDetails { get; set; }

        /// <summary>Провизор подтверждает полное гашение рецепта</summary>
        public bool IsFullyFulfilled { get; set; }

        /// <summary>Данные о медицинском препарате одной строкой</summary>
        public string SoldMedsFull { get; set; }

        /// <summary>Данные о медицинском препарате по тегам</summary>
        public SoldMedsPars SoldMedsPars { get; set; }

        /// <summary>Сумма за покупку лекарств по электронному рецепту. Не может превышать доступный лимит</summary>
        public string Amount { get; set; }
    }

    /// <summary>Данные о проданном медицинском препарате по тегам</summary>
    public class SoldMedsPars
    {
        /// <summary>Наименование</summary>
        public string Name { get; set; }

        /// <summary>Международное непатентованное наименование</summary>
        public string Mnn { get; set; }

        /// <summary>Дозировка</summary>
        public string Dose { get; set; }

        /// <summary>Лекарственная форма</summary>
        public string LekForma { get; set; }

        /// <summary>Фасовка. Что именно продали</summary>
        public string Count { get; set; }
    }

    /// <summary>Результат списания</summary>
    public class CaptureHoldResponse
    {
        /// <summary>ID рецепта</summary>
        public string RecipeId { get; set; }

        /// <summary>ID заявки</summary>
        public string ApplicationId { get; set; }

        /// <summary>Доступный остаток компенсации</summary>
        public string RemainingLimit { get; set; }

        /// <summary>Статус рецепта: UNFULFILLED или FULFILLED</summary>
        public string RecipeStatus { get; set; }
    }

    // --- Journal ---
    /// <summary>Журнал операций за период</summary>
    public class JournalResponse
    {
        /// <summary>Итоговая сумма продаж за период</summary>
        public string TotalSum { get; set; }

        /// <summary>Общее количество операций за период</summary>
        public int TotalCount { get; set; }

        /// <summary>Список операций</summary>
        public List<JournalItem> Items { get; set; }
    }

    /// <summary>Операция продажи</summary>
    public class JournalItem
    {
        /// <summary>Идентификатор чека/оплаты от платёжной системы аптеки</summary>
        public string ChequeId { get; set; }

        /// <summary>ID рецепта</summary>
        public string RecipeId { get; set; }

        /// <summary>Хэш PAN карты</summary>
        public string Hashpan { get; set; }

        /// <summary>Данные о проданном медицинском препарате одной строкой</summary>
        public string SoldMedsFull { get; set; }

        /// <summary>Сумма продажи</summary>
        public string TotalAmount { get; set; }

        /// <summary>ID провизора</summary>
        public string PharmacistId { get; set; }

        /// <summary>Комментарий провизора</summary>
        public string PartialSaleComment { get; set; }

        /// <summary>Дата и время операции (ISO)</summary>
        public string CreatedAt { get; set; }
    }

    // --- Errors ---
    /// <summary>Единый формат ошибки</summary>
    public class ErrorResponse
    {
        /// <summary>Машиночитаемый код ошибки (например, VALIDATION_ERROR)</summary>
        public string Code { get; set; }

        /// <summary>Сообщение об ошибке</summary>
        public string Message { get; set; }

        /// <summary>Краткое описание проблемы (для ошибок валидации)</summary>
        public string Summary { get; set; }
    }
}
