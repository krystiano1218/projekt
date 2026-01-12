using Api.Services;

namespace Api.Endpoints;

public static class PaymentEndpoints
{
    public static void MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/payments");

        // create fake payment
        group.MapPost("/create/{reservationId:guid}", async (
            Guid reservationId,
            PaymentService service) =>
        {
            var payment = await service.CreatePaymentIntentAsync(
                reservationId,
                amount: 1000 // fake cena
            );

            return Results.Ok(payment);
        });

        // confirm fake payment
        group.MapPost("/{paymentIntentId:guid}/confirm", async (
            Guid paymentIntentId,
            PaymentService service) =>
        {
            await service.ConfirmPaymentAsync(paymentIntentId);
            return Results.NoContent();
        });
    }
}