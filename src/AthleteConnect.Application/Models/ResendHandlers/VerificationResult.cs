using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Models.ResendHandlers
{
    public class VerificationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public static VerificationResult SuccessResult(string message) =>
            new()
            { Success = true, Message = message };

        public static VerificationResult FailureResult(string message) =>
            new()
            { Success = false, Message = message };
    }

}
