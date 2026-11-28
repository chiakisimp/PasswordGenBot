using PasswordGenBot.Services;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace PasswordGenBot.Bot
{
    public class TelegramBot
    {
        private readonly ITelegramBotClient _botClient;

        private readonly PasswordGenerator _passwordGenerator = new();

        private readonly Dictionary<long, UserSettings> _userSettings = new();

        private readonly Dictionary<long, string> _userStates = new();

        public TelegramBot(string token)
        {
            _botClient = new TelegramBotClient(token);
        }

        public void Start(CancellationToken cancellationToken)
        {
            _botClient.StartReceiving(
                HandleUpdateAsync,
                HandleErrorAsync,
                cancellationToken: cancellationToken
            );

            Console.WriteLine("Telegram bot started!");
        }

        private async Task HandleUpdateAsync(
            ITelegramBotClient botClient,
            Update update,
            CancellationToken cancellationToken)
        {
            if (update.CallbackQuery is { } callbackQuery)
            {
                await HandleCallbackQuery(
                    callbackQuery,
                    cancellationToken);

                return;
            }


            if (update.Message is not { } message)
                return;

            if (message.Text is not { } messageText)
                return;

            long chatId = message.Chat.Id;

            if (_userStates.TryGetValue(chatId, out string? state)
                && state == "waiting_length")
            {
                if (!int.TryParse(messageText, out int length))
                {
                    await botClient.SendMessage(
                        chatId,
                        "Введи целое число.",
                        cancellationToken: cancellationToken);

                    return;
                }

                if (!_userSettings.ContainsKey(chatId))
                    _userSettings[chatId] = new UserSettings();

                _userStates.Remove(chatId);

                var settings = _userSettings[chatId];

                try
                {
                    string password = _passwordGenerator.GeneratePassword(
                        length,
                        settings.IncludeLowercase,
                        settings.IncludeUppercase,
                        settings.IncludeDigits,
                        settings.IncludeSpecialCharacters
                    );

                    await botClient.SendMessage(
                        chatId,
                        $"Твой пароль: {password}",
                        cancellationToken: cancellationToken
                    );
                }
                catch (ArgumentException ex)
                {
                    await botClient.SendMessage(
                        chatId,
                        ex.Message,
                        cancellationToken: cancellationToken
                    );
                }

                return;
            }

            Console.WriteLine($"Received message: {messageText}");

            switch (messageText)
            {
                case "/start":
                    await SendWelcomeMessage(chatId, cancellationToken);
                    break;

                case "/help":
                    await botClient.SendMessage(
                        chatId,
                        "Я генерирую случайные пароли. Используй /start для начала.",
                        cancellationToken: cancellationToken);
                    break;

                case "🔐 Создать пароль":
                    if (!_userSettings.ContainsKey(chatId))
                    {
                        _userSettings[chatId] = new UserSettings();
                    }

                    await SendLengthMenu(chatId, cancellationToken);
                    break;

                case "⚙️ Настройки":
                    if (!_userSettings.ContainsKey(chatId))
                    {
                        _userSettings[chatId] = new UserSettings();
                    }

                    await SendCharacterSettings(chatId, cancellationToken);
                    break;

                default:
                    await botClient.SendMessage(
                        chatId,
                        "Неизвестная команда.",
                        cancellationToken: cancellationToken);
                    break;
            }
        }

        private async Task SendWelcomeMessage(
            long chatId,
            CancellationToken cancellationToken)
        {
            var keyboard = new ReplyKeyboardMarkup(
                new[]
                {
                    new KeyboardButton[]
                    {
                        "🔐 Создать пароль"
                    },
                    new KeyboardButton[]
                    {
                        "⚙️ Настройки"
                    },
                })
            { 
                ResizeKeyboard = true
            };

            await _botClient.SendMessage(
                chatId,
                "Привет! \n\n" +
                "Я помогу тебе создавать надёжные случайные пароли. \n\n" +
                "Выбери действие в меню:",
                replyMarkup: keyboard,
                cancellationToken: cancellationToken
            );
        }

        private Task HandleErrorAsync(
            ITelegramBotClient botClient,
            Exception exception,
            CancellationToken cancellationToken)
        {
            Console.WriteLine($"Telegram error: {exception.Message}");

            return Task.CompletedTask;
        }

        private async Task SendLengthMenu(
            long chatId,
            CancellationToken cancellationToken)
        {
            _userStates[chatId] = "waiting_length";

            await _botClient.SendMessage(
                chatId,
                "Введи желаемую длину пароля (от 6 до 64 символов).",
                cancellationToken: cancellationToken);
        }

        private async Task HandleCallbackQuery(
            CallbackQuery callbackQuery,
            CancellationToken cancellationToken)
        {
            if (callbackQuery.Message is not { } message)
                return;

            long chatId = message.Chat.Id;

            if (!_userSettings.ContainsKey(chatId))
            {
                _userSettings[chatId] = new UserSettings();
            }

            var settings = _userSettings[chatId];

            string data = callbackQuery.Data ?? "";

            if (data.StartsWith("toggle_"))
            {
                switch (data)
                {
                    case "toggle_lower":
                        settings.IncludeLowercase = !settings.IncludeLowercase;
                        break;

                    case "toggle_upper":
                        settings.IncludeUppercase = !settings.IncludeUppercase;
                        break;

                    case "toggle_digits":
                        settings.IncludeDigits = !settings.IncludeDigits;
                        break;

                    case "toggle_special":
                        settings.IncludeSpecialCharacters = !settings.IncludeSpecialCharacters;
                        break;
                }
            }

            await _botClient.AnswerCallbackQuery(
                callbackQuery.Id,
                cancellationToken: cancellationToken);

            await SendCharacterSettings(
                chatId,
                cancellationToken);
        }

        private async Task SendCharacterSettings(
            long chatId,
            CancellationToken cancellationToken)
        {
            var settings = _userSettings[chatId];

            var keyboard = new InlineKeyboardMarkup(
                new[]
                {
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData(
                            $"{(settings.IncludeLowercase ? "✅" : "❌")} a-z",
                            "toggle_lower")
                    },
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData(
                            $"{(settings.IncludeUppercase ? "✅" : "❌")} A-Z",
                            "toggle_upper")
                    },
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData(
                            $"{(settings.IncludeDigits ? "✅" : "❌")} 0-9",
                            "toggle_digits")
                    },
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData(
                            $"{(settings.IncludeSpecialCharacters ? "✅" : "❌")} !@#$",
                            "toggle_special")
                    }
                });

            await _botClient.SendMessage(
                chatId,
                "Настрой типы символов для пароля:",
                replyMarkup: keyboard,
                cancellationToken: cancellationToken
            );
        }
    }
}
