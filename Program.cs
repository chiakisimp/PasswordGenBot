using PasswordGenBot.Bot;

string? token = Environment.GetEnvironmentVariable("BOT_TOKEN");

if (string.IsNullOrWhiteSpace(token))
{
    throw new Exception("BOT_TOKEN is not configured!");
}

var bot = new TelegramBot(token);

using var cancellationTokenSource = new CancellationTokenSource();

Console.CancelKeyPress += (sender, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellationTokenSource.Cancel();
};

bot.Start(cancellationTokenSource.Token);

try
{
    await Task.Delay(
        Timeout.Infinite,
        cancellationTokenSource.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Bot stopped.");
}