using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Common.Interfaces;
using DigitalWalletSystem.Shared.Results;
using MediatR;


namespace DigitalWalletSystem.Application.Common.Behaviors
{
    public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ITransactionalCommand
    where TResponse : Result // Works if Result<T> inherits from Result
    {
        private readonly IUnitOfWork _unitOfWork;

        public TransactionBehavior(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var response = await next();

                // Expected business failure (e.g., email already exists) -> Rollback cleanly
                if (!response.IsSuccess)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return response;
                }

                // Everything succeeded -> Commit to DB
                await _unitOfWork.CommitTransactionAsync();
                return response;
            }
            catch
            {
                // Unexpected crash (in handler OR during CommitAsync) -> Rollback and let Global Middleware log & return 500
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }

}
