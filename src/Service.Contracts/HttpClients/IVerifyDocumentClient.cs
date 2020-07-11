//using System.IO;
//using System.Threading.Tasks;
//using Refit;

//namespace com.gbg.VerifyDocumentImage.Service.Contracts
//{
//    public interface IVerifyDocumentClient
//    {
//        //[Multipart]
//        //[Post("Document")]
//        //Task<BaseVerificationResponse> ProcessImage([AliasAs("file")] StreamPart imageStream,
//        //  [Header("Authorization")] string authorization,
//        //  [Header("customer-reference")] string customerReference = "",
//        //  [Header("gbg-correlation-id")] string GbgCorrelationId = "",
//        //  [Header("tolerance")] string tolerance = ""
//        //  );

//        [Multipart]
//        [Post("/document")]
//        Task<BaseVerificationResponse> ProcessImage([AliasAs("file")] Stream imageStream,
//        [Header("person-id")] string personId,
//        [Header("Authorization")] string authorization,
//        [Header("customer-reference")] string customerReference = "",
//        [Header("gbg-correlation-id")] string GbgCorrelationId = "",
//        [Header("tolerance")] string tolerance = ""
//        );

//        [Multipart]
//        [Post("/{document-id}")]
//        Task<BaseVerificationResponse> ProcessImageExistDocument([AliasAs("file")] Stream imageStream, [AliasAs("document-id")]string documentId,
//          [Header("person-id")] string personId,
//          [Header("Authorization")] string authorization,
//          [Header("customer-reference")] string customerReference = "",
//          [Header("gbg-correlation-id")] string GbgCorrelationId = "",
//          [Header("tolerance")] string tolerance = ""
//      );
//    }
//}
