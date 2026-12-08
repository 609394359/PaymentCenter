/*
* ==============================================================================
*
* FileName: CapTransaction.cs
* Created: 2026/12/1 14:06:55
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using DotNetCore.CAP.Transport;
using DotNetCore.CAP;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace Payment.Services.Extensions
{
    public class CapTransaction : CapTransactionBase
    {
        public CapTransaction(IDispatcher dispatcher, IAdo ado) : base(dispatcher)
        {
            Ado = ado;
            DbTransaction = ado.Transaction;
        }

        public IAdo Ado { get; set; }

        public override void Commit()
        {
            Ado.CommitTran();
            Flush();
        }

        public override async Task CommitAsync(CancellationToken cancellationToken = default)
        {
            await Ado.CommitTranAsync();
            await FlushAsync();
        }

        public override void Dispose()
        {
            Ado.Dispose();
        }

        public override void Rollback()
        {
            Ado.RollbackTran();
        }

        public override async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            await Ado.RollbackTranAsync();
        }
    }
    public static class Extensions
    {
        public static ICapTransaction BeginCapTransaction(this ISqlSugarClient sugarClient, ICapPublisher publisher, bool autoCommit = false)
        {
            var dispatcher = publisher.ServiceProvider.GetRequiredService<IDispatcher>();
            sugarClient.Ado.BeginTran();
            var transaction = new CapTransaction(dispatcher, sugarClient.Ado)
            {
                AutoCommit = autoCommit
            };
            return publisher.Transaction = transaction;
        }

        /// <summary>  
        /// 开启一个异步步的 CAP 事务。  
        /// </summary>  
        public static Task<ICapTransaction> BeginCapTransactionAsync(this ISqlSugarClient sugarClient, ICapPublisher publisher, bool autoCommit = false)
        {
            var dispatcher = publisher.ServiceProvider.GetRequiredService<IDispatcher>();
            sugarClient.Ado.BeginTran();

            var transaction = new CapTransaction(dispatcher, sugarClient.Ado)
            {
                AutoCommit = autoCommit
            };
            publisher.Transaction = transaction;
            return Task.FromResult<ICapTransaction>(transaction);
        }
    }
}
