using Microsoft.Extensions.Logging;
using Pack.Shared.Abstractions.Commands;

namespace Pack.Infrastructure.Logging;

internal sealed class LoggingCommandHandlerDecorator<TCommand> : ICommandHandler<TCommand> where TCommand : class, ICommand
{
    private readonly ICommandHandler<TCommand> _commandHandler;
    private readonly ILogger<LoggingCommandHandlerDecorator<TCommand>> _logger;
    
    
    public async Task HandleAsync(TCommand command)
    {
        var commandType = command.GetType().Name;

        try
        {
            _logger.LogInformation($"Started proccessing {commandType} command");
            await _commandHandler.HandleAsync(command);
            _logger.LogInformation($"Finish proccessing {commandType} command");
        }
        catch (Exception e)
        {
            _logger.LogError($"Failed to process {commandType} command");
            throw;
        }
    }
}