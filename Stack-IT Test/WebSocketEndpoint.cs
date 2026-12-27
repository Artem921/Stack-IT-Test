using Application.Services.Calculations.Interfaces;
using Domain.ValueObjects;
using Stack_IT_Test.Models.Requests;
using Stack_IT_Test.Models.Responses;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Stack_IT_Test
{
    /// <summary>
    /// WebSocket-эндпоинт для расчёта начислений по лицевому счёту
    /// </summary>
    public class WebSocketEndpoint
    {
        /// <inheritdoc cref="ICalculationAccruedService"/>
        private readonly ICalculationAccruedService _calculationAccruedService;

        public WebSocketEndpoint(ICalculationAccruedService calculationAccruedService)
        {
            _calculationAccruedService = calculationAccruedService;
        }

        /// <summary>
        /// Обрабатывает WebSocket
        /// </summary>
        /// <param name="webSocket">Экземпляр WebSocket-соединения</param>
        /// <param name="ct"><inheritdoc cref="CancellationToken" /></param>
        public async Task HandleAsync(WebSocket webSocket, CancellationToken ct)
        {
            var buffer = new byte[8192];

            try
            {
                while (webSocket.State == WebSocketState.Open && !ct.IsCancellationRequested)
                {
                    var json = await ReceiveMessageAsync(webSocket, buffer, ct);

                    if (json == null)
                    {
                        await CloseGracefullyAsync(webSocket);
                        return;
                    }

                    await ProcessMessageAsync(webSocket, json, ct);
                }
            }
            catch (WebSocketException ex)
            {
                Console.WriteLine("Ошибка WebSocket: " + ex.Message);
                throw;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Отмена операции");
                throw;
            }
            finally
            {
                await CloseGracefullyAsync(webSocket);
                webSocket.Dispose();
            }
        }

        /// <summary>
        /// Читает данные из вэбсокета
        /// </summary>
        /// <param name="webSocket">Экземпляр WebSocket</param>
        /// <param name="buffer">Буфер для чтения фрагментов сообщения.</param>
        /// <param name="ct"><inheritdoc cref="CancellationToken" /></param>
        /// <returns>Текст сообщения</returns>
        private static async Task<string?> ReceiveMessageAsync(
            WebSocket webSocket,
            byte[] buffer,
            CancellationToken ct)
        {
            using var ms = new MemoryStream();
            WebSocketReceiveResult result;

            do
            {
                result = await webSocket.ReceiveAsync(buffer, ct);

                if (result.MessageType == WebSocketMessageType.Close)
                    return null;

                ms.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            return Encoding.UTF8.GetString(ms.ToArray());
        }

        /// <summary>
        /// Десериализация запроса в json
        /// </summary>
        /// <param name="webSocket">Экземпляр WebSocket</param>
        /// <param name="json">Текст входящего JSON-сообщения</param>
        /// <param name="ct"><inheritdoc cref="CancellationToken" /></param>
        private async Task ProcessMessageAsync(
            WebSocket webSocket,
            string json,
            CancellationToken ct)
        {
            AccrualRequest? request;
            try
            {
                request = JsonSerializer.Deserialize<AccrualRequest>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                await SendErrorAsync(webSocket, "Некорректный JSON", ct);
                return;
            }

            if (request == null || string.IsNullOrEmpty(request.UtilityAccountId))
            {
                await SendErrorAsync(webSocket, "Идентификатор лицевого счёта не может быть пустым", ct);
                return;
            }

            if (!Guid.TryParse(request.UtilityAccountId, out var id))
            {
                await SendErrorAsync(webSocket, "Идентификатор не является действительным GUID", ct);
                return;
            }

            if (request.StartDate.Month < 2)
            {
                await SendErrorAsync(webSocket, "Месяц начала периода должен быть не меньше 2", ct);
                return;
            }

            if (request.EndDate.Month > 10)
            {
                await SendErrorAsync(webSocket, "Месяц окончания периода должен быть не больше 10", ct);
                return;
            }



            var startDate = new Date(request.StartDate.Year, request.StartDate.Month);
            var endDate = new Date(request.EndDate.Year, request.EndDate.Month);

            try
            {

                var result = await _calculationAccruedService
                    .CalculateAccruedAsync(id, startDate, endDate, ct);

                var response = new AccrualResponse(
                    result.UtilityAcountId,
                    result.Address,
                    result.Amount);

                await SendJsonAsync(webSocket, response, ct);
            }
            catch (Exception ex)
            {
                await SendErrorAsync(webSocket, ex.Message, ct);
            }
        }

        /// <summary>
        /// Сериализует объект в JSON 
        /// </summary>
        /// <param name="webSocket">Экземпляр WebSocket-</param>
        /// <param name="payload">Объект для отправки</param>
        /// <param name="ct"><inheritdoc cref="CancellationToken" /></param>
        private static async Task SendJsonAsync(
            WebSocket webSocket,
            object payload,
            CancellationToken ct)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await webSocket.SendAsync(bytes, WebSocketMessageType.Text, true, ct);
        }

        /// <summary>
        /// Отправляет клиенту JSON с сообщением об ошибке
        /// </summary>
        /// <param name="webSocket">Экземпляр WebSocket</param>
        /// <param name="message">Текст ошибки</param>
        /// <param name="ct"><inheritdoc cref="CancellationToken" /></param>
        private static Task SendErrorAsync(
            WebSocket webSocket,
            string message,
            CancellationToken ct)
        {
            return SendJsonAsync(webSocket, new { error = message }, ct);
        }

        /// <summary>
        /// Корректно закрывает WebSocket<see cref="WebSocketCloseStatus.NormalClosure"/>,
        /// </summary>
        /// <param name="webSocket">Экземпляр WebSocket-соединения</param>
        private static async Task CloseGracefullyAsync(WebSocket webSocket)
        {
            if (webSocket.State == WebSocketState.Open)
            {
                try
                {
                    await webSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Соединение закрыто",
                        CancellationToken.None);
                }
                catch { }
            }
        }
    }
}