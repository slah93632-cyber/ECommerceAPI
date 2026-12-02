using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Common
{
  

  public record Error(string Code, string Description, ErrorType ErrorType = ErrorType.Failure)
  {
        public static Error Failure(string code = "General.Failure", string decription = "General Failure has occurred") => new(code, decription, ErrorType.Failure);
        public static Error Validation(string code = "General.Validation", string decription = "General Validation has occurred") => new(code, decription, ErrorType.Validation);
        public static Error NotFound(string code = "General.NotFound", string decription = "General NotFound has occurred") => new(code, decription, ErrorType.NotFound);
        public static Error Confilct(string code = "General.Confilct", string decription = "General Confilct has occurred") => new(code, decription, ErrorType.Confilct);
        public static Error Unauthorized(string code = "General.Unauthorized", string decription = "General Unauthorized has occurred") => new(code, decription, ErrorType.Unauthorized);
        public static Error Forbidden(string code = "General.Forbidden", string decription = "General Forbidden has occurred") => new(code, decription, ErrorType.Forbidden);
        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string decription = "General InvalidCredentials has occurred") => new(code, decription, ErrorType.InvalidCredentials);

  }


  public enum ErrorType
  {
        Failure = 0,
        Validation = 1,
        NotFound = 2,      
        Confilct = 3,  
        Unauthorized = 4,    
        Forbidden = 5,    
        InvalidCredentials = 6,
  }    

 
}
