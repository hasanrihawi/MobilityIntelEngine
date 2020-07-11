using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace com.Shared.Core.HttpClient
{
  public  class RefitResponse<T>
    {
        public HttpResponseHeaders Headers { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public T Content { get; set; }
    }
}
