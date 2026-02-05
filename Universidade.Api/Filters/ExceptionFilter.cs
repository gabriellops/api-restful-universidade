using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Enums;
using Universidade.Domain.Exceptions;
using Universidade.Domain.Utils;

namespace Universidade.Api.Filters
{
    public class ExceptionFilter : ExceptionFilterAttribute
    {
        public override Task OnExceptionAsync(ExceptionContext context)
        {
            var response = new InformacaoResponse();

            if (context.Exception is InformacaoException)
            {
                var informacaoException = (InformacaoException)context.Exception;

                response.Codigo = informacaoException.Codigo;
                response.Mensagens = informacaoException.Mensagens;
                response.Detalhe = context.Exception?.InnerException?.Message;
            }
            else
            {
                response.Codigo = EStatusException.Erro;
                response.Mensagens = new List<string> { "Erro inesperdado" };
                response.Detalhe = context.Exception?.InnerException?.Message;
            }

            context.Result = new ObjectResult(response)
            {
                StatusCode = response.Codigo.GetStatusCode()
            };

            OnException(context);
            return Task.CompletedTask;
        }
    }
}