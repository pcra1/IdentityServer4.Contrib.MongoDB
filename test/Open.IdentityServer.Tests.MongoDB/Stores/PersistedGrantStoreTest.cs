using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Open.IdentityServer.MongoDB.Entities;
using Open.IdentityServer.MongoDB.Interfaces;
using Open.IdentityServer.MongoDB.Stores;
using Open.IdentityServer.Stores;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.Stores
{
    public class PersistedGrantStoreTest
    {
        private readonly TaskCompletionSource _deletion = new TaskCompletionSource();
        private readonly PersistedGrantStore _store;

        public PersistedGrantStoreTest()
        {
            _store = new PersistedGrantStore(
                new PendingDeletionDbContext(_deletion.Task),
                NullLogger<PersistedGrantStore>.Instance);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Remove_CompletesOnlyAfterTheDeletion(bool removeAll)
        {
            Task removal = Remove(removeAll);

            Assert.False(removal.IsCompleted);

            _deletion.SetResult();
            await removal;
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Remove_WhenTheDeletionFails_Throws(bool removeAll)
        {
            _deletion.SetException(new TimeoutException());

            await Assert.ThrowsAsync<TimeoutException>(() => Remove(removeAll));
        }

        private Task Remove(bool removeAll)
        {
            return removeAll
                ? _store.RemoveAllAsync(new PersistedGrantFilter { SubjectId = "subject" })
                : _store.RemoveAsync("key");
        }

        private sealed class PendingDeletionDbContext : IPersistedGrantDbContext
        {
            private readonly Task _deletion;

            public PendingDeletionDbContext(Task deletion)
            {
                _deletion = deletion;
            }

            public IQueryable<PersistedGrant> PersistedGrants => throw new NotSupportedException();

            public Task Remove(Expression<Func<PersistedGrant, bool>> filter) => _deletion;

            public Task RemoveExpired() => throw new NotSupportedException();

            public Task InsertOrUpdate(Expression<Func<PersistedGrant, bool>> filter, PersistedGrant entity) => throw new NotSupportedException();

            public async Task<bool> TryRemove(Expression<Func<PersistedGrant, bool>> filter)
            {
                await _deletion;
                return true;
            }

            public Task<bool> TryReplace(Expression<Func<PersistedGrant, bool>> filter, PersistedGrant entity) => throw new NotSupportedException();

            public void Dispose()
            {
            }
        }
    }
}
