using Infrastructre.MvcResources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ReturnId { get; set; }

        public OperationResult() { }

        public OperationResult(bool success, string message, int returnId = 0)
        {
            Success = success;
            Message = message;
            ReturnId = returnId;
        }

        // Success with custom message and optional returnId
        public static OperationResult Succeeded(string message = null, int returnId = 0)
        {
            return new OperationResult(true, message ?? Global.OperationSuccess, returnId);
        }

        // Failure with custom message
        public static OperationResult Failure(string message = null)
        {
            return new OperationResult(false, message ?? Global.Failed);
        }

        // NotFound with optional custom message
        public static OperationResult NotFound(string message = null)
        {
            return new OperationResult(false, message ?? Global.NotFound);
        }
    }

}
