
using DigitalWalletSystem.Application.Abstractions.Bcakground;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWalletSystem.Infrastructure.BackGround
{
    internal class HangfireBackgroundJobQueue : IBackgroundJobQueue
    {

        private readonly IBackgroundJobClient backgroundJobClient;


        public HangfireBackgroundJobQueue(IBackgroundJobClient backgroundJobClient)
        {
            this.backgroundJobClient = backgroundJobClient;
        }
        public void Enqueue<TService>(Expression<Func<TService, Task>> methodCall) where TService : class
        {

            backgroundJobClient.Enqueue<TService>(methodCall);
       

        }
    }
}
