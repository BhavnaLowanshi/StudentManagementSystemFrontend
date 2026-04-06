//using System;
//using System.Collections.Generic;
//using System.Text;

//using System.Net.Http.Headers;

//namespace School_DPS.Services
//{
//    public class AuthHeaderHandler : DelegatingHandler
//    {
//        protected override async Task<HttpResponseMessage> SendAsync(
//            HttpRequestMessage request,
//            CancellationToken cancellationToken)
//        {
//            var token = await SecureStorage.GetAsync("token");

//            if (!string.IsNullOrEmpty(token))
//            {
//                request.Headers.Authorization =
//                    new AuthenticationHeaderValue("Bearer", token);
//            }

//            return await base.SendAsync(request, cancellationToken);
//        }
//    }
//}


//using System;
//using System.Collections.Generic;
//using System.Text;

//using System.Net.Http.Headers;

//namespace School_DPS.Services
//{
//    public class AuthHeaderHandler : DelegatingHandler
//    {
//        protected override async Task<HttpResponseMessage> SendAsync(
//            HttpRequestMessage request,
//            CancellationToken cancellationToken)
//        {
//            var token = await SecureStorage.GetAsync("token");

//            if (!string.IsNullOrEmpty(token))
//            {
//                request.Headers.Authorization =
//                    new AuthenticationHeaderValue("Bearer", token);
//            }

//            return await base.SendAsync(request, cancellationToken);
//        }
//    }
//}


using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;

public class AuthHeaderHandler : DelegatingHandler
{
    private readonly ProtectedLocalStorage _storage;

    public AuthHeaderHandler(ProtectedLocalStorage storage)
    {
        _storage = storage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var tokenResult = await _storage.GetAsync<string>("token");

        if (tokenResult.Success && !string.IsNullOrEmpty(tokenResult.Value))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", tokenResult.Value);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
