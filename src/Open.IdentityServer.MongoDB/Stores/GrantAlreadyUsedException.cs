// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using System;

namespace Open.IdentityServer.MongoDB.Stores
{
    /// <summary>
    /// Thrown when a single-use grant was already consumed or removed, for example by a simultaneous request.
    /// </summary>
    public sealed class GrantAlreadyUsedException : Exception
    {
        public GrantAlreadyUsedException()
            : base("The grant has already been used or removed.")
        {
        }
    }
}
