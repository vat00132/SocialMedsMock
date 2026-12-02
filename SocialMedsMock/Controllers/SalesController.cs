using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedsMock.Models;
using SocialMedsMock.Services;

namespace SocialMedsMock.Controllers
{
    [ApiController]
    [Route("api/v1/sales")]
    [Authorize] // Требуем авторизацию для всего контроллера
    public class SalesController : ControllerBase
    {
        /// <summary>Аутентификация Кассы/Аптеки</summary>
        /// <remarks>
        /// Проверяет учетные данные и возвращает JWT-токен.
        ///
        /// Мок принимает любые учетные данные и возвращает фиксированный токен.
        /// Полученный токен передавайте в остальные методы через кнопку **Authorize**.
        /// </remarks>
        /// <param name="request">Логин (id-филиала.id-кассы), пароль и идентификаторы аптеки</param>
        [HttpPost("auth")]
        [AllowAnonymous] // Разрешаем анонимный доступ к методу аутентификации
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public ActionResult<AuthResponse> Auth([FromBody] AuthRequest request)
        {
            return Ok(MockDataFactory.GetAuthResponse());
        }

        /// <summary>Поиск эл.рецептов по hashpan</summary>
        /// <remarks>
        /// Считывание карты, идентификация получателя МП, запрос эл.рецептов
        /// с доступной суммой компенсации.
        ///
        /// Мок игнорирует переданный `hashpan` и возвращает фиксированный набор заявок.
        /// </remarks>
        /// <param name="request">Хэш PAN карты (40 hex-символов)</param>
        [HttpPost("recipient/search")]
        [ProducesResponseType(typeof(RecipientSearchResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public ActionResult<RecipientSearchResponse> RecipientSearch([FromBody] RecipientSearchRequest request)
        {
            return Ok(MockDataFactory.GetRecipientSearchResponse());
        }

        /// <summary>Поиск резерва</summary>
        /// <remarks>
        /// Поиск всех активных резервов по id заявки.
        ///
        /// Мок игнорирует `applicationId` и возвращает фиксированный список резервов.
        /// </remarks>
        /// <param name="applicationId">ID заявки</param>
        [HttpGet("holds/{applicationId}")]
        [ProducesResponseType(typeof(HoldsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public ActionResult<HoldsResponse> GetHolds([FromRoute] string applicationId)
        {
            return Ok(MockDataFactory.GetHoldsResponse());
        }

        /// <summary>Запрос журнала операций</summary>
        /// <remarks>
        /// Журнал операций, ограниченный по id конкретной аптеки и id кассы,
        /// с итоговой суммой за выбранный период.
        ///
        /// Мок игнорирует параметры и возвращает фиксированный набор операций.
        /// </remarks>
        /// <param name="startDate">Начало периода (YYYY-MM-DD)</param>
        /// <param name="endDate">Конец периода (YYYY-MM-DD)</param>
        /// <param name="limit">Количество записей на странице (1-200, по умолчанию 50)</param>
        /// <param name="offset">Смещение для пагинации (по умолчанию 0)</param>
        [HttpGet("journal")]
        [ProducesResponseType(typeof(JournalResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public ActionResult<JournalResponse> GetJournal(
            [FromQuery] string startDate,
            [FromQuery] string endDate,
            [FromQuery] int limit = 50,
            [FromQuery] int offset = 0)
        {
            return Ok(MockDataFactory.GetJournalResponse());
        }

        /// <summary>Резервирование средств</summary>
        /// <remarks>
        /// Создает резерв средств лимита. Сумма блокируется, но не списывается
        /// до подтверждения через метод `/capture`.
        ///
        /// Мок игнорирует тело запроса и возвращает фиксированный резерв в статусе `DOC_PENDING`.
        /// </remarks>
        /// <param name="idempotencyKey">Уникальный ключ операции (UUID v4)</param>
        /// <param name="request">ID заявки и сумма резервирования в рублях</param>
        [HttpPost("holds")]
        [ProducesResponseType(typeof(CreateHoldResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public ActionResult<CreateHoldResponse> CreateHold(
            [FromHeader(Name = "idempotency-key")] string idempotencyKey,
            [FromBody] CreateHoldRequest request)
        {
            return Ok(MockDataFactory.GetCreateHoldResponse());
        }

        /// <summary>Отмена резервирования средств</summary>
        /// <remarks>
        /// Отменяет активный резерв и сразу освобождает средства.
        ///
        /// Мок игнорирует `id` и возвращает фиксированный результат в статусе `DOC_CANCELED`.
        /// </remarks>
        /// <param name="id">ID созданного резерва-платежного документа</param>
        /// <param name="idempotencyKey">Уникальный ключ операции (UUID v4)</param>
        [HttpPost("holds/{id}/reverse")]
        [ProducesResponseType(typeof(ReverseHoldResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        public ActionResult<ReverseHoldResponse> ReverseHold(
            [FromRoute] string id,
            [FromHeader(Name = "idempotency-key")] string idempotencyKey)
        {
            return Ok(MockDataFactory.GetReverseHoldResponse());
        }

        /// <summary>Списание</summary>
        /// <remarks>
        /// Метод проведения списания, обновления статусов и лимитов.
        ///
        /// Мок игнорирует тело запроса и возвращает фиксированный результат
        /// со статусом рецепта `FULFILLED`.
        /// </remarks>
        /// <param name="id">ID созданного резерва-платежного документа</param>
        /// <param name="idempotencyKey">Уникальный ключ операции (UUID v4)</param>
        /// <param name="request">Данные о продаже: чек, рецепт, препарат, сумма</param>
        [HttpPost("holds/{id}/capture")]
        [ProducesResponseType(typeof(CaptureHoldResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public ActionResult<CaptureHoldResponse> CaptureHold(
            [FromRoute] string id,
            [FromHeader(Name = "idempotency-key")] string idempotencyKey,
            [FromBody] CaptureHoldRequest request)
        {
            return Ok(MockDataFactory.GetCaptureHoldResponse());
        }
    }
}
