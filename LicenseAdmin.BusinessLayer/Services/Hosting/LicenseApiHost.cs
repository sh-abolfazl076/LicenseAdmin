using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using LicenseAdmin.BusinessLayer.Models;

namespace LicenseAdmin.BusinessLayer.Services
{
    /// <summary>
    /// Hosts the license HTTP API.
    /// </summary>
    public class LicenseApiHost
    {
        // نام سرویس ویندوز که API را اجرا می‌کند
        public const string ServiceName = "LicenseAdminService";

        private const string Prefix =
            "http://+:5000/";

        private const string ActivationPath =
            "/api/license/activate";

        private const string ValidationPath =
            "/api/license/validate";

        private const string AnnouncementAnswerPath =
            "/api/announcement/answer";
        private const string DeactivationPath =
            "/api/license/deactivate";

        private readonly HttpListener _listener;

        private readonly ActivationService _activationService;

        private readonly LicenseValidationService
            _licenseValidationService;

        private readonly AnnouncementService
            _announcementService;

        private readonly JavaScriptSerializer _serializer;

        private CancellationTokenSource
            _cancellationTokenSource;

        private Task _listenerTask;

        public LicenseApiHost()
        {
            _listener =
                new HttpListener();

            _activationService =
                new ActivationService();

            _licenseValidationService =
                new LicenseValidationService();

            _announcementService =
                new AnnouncementService();

            _serializer =
                new JavaScriptSerializer();
        }

        public void Start()
        {
            if (_listener.IsListening)
            {
                return;
            }

            _listener.Prefixes.Clear();

            _listener.Prefixes.Add(
                Prefix);

            _cancellationTokenSource =
                new CancellationTokenSource();

            _listener.Start();

            _listenerTask =
                Task.Run(
                    () => ListenAsync(
                        _cancellationTokenSource.Token));
        }

        public void Stop()
        {
            if (!_listener.IsListening)
            {
                return;
            }

            try
            {
                if (_cancellationTokenSource != null)
                {
                    _cancellationTokenSource.Cancel();
                }

                _listener.Stop();

                if (_listenerTask != null)
                {
                    try
                    {
                        _listenerTask.Wait(
                            TimeSpan.FromSeconds(2));
                    }
                    catch
                    {
                        // Ignore listener shutdown errors.
                    }
                }
            }
            finally
            {
                if (_cancellationTokenSource != null)
                {
                    _cancellationTokenSource.Dispose();

                    _cancellationTokenSource =
                        null;
                }

                _listenerTask =
                    null;
            }
        }

        private async Task ListenAsync(
            CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                HttpListenerContext context;

                try
                {
                    context =
                        await _listener
                            .GetContextAsync();
                }
                catch
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    continue;
                }

                _ = Task.Run(
                    () => HandleRequest(context),
                    cancellationToken);
            }
        }

        private void HandleRequest(
            HttpListenerContext context)
        {
            HttpListenerResponse response =
                context.Response;

            try
            {
                AddCorsHeaders(
                    response);

                if (context.Request.HttpMethod
                    .Equals(
                        "OPTIONS",
                        StringComparison.OrdinalIgnoreCase))
                {
                    response.StatusCode =
                        (int)HttpStatusCode.OK;

                    response.Close();

                    return;
                }

                string path =
                    context.Request.Url.AbsolutePath;

                if (path.Equals(
                    ActivationPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    HandleActivation(
                        context,
                        response);

                    return;
                }

                if (path.Equals(
                    ValidationPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    HandleValidation(
                        context,
                        response);

                    return;
                }

                if (path.Equals(
                    AnnouncementAnswerPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    HandleAnnouncementAnswer(
                        context,
                        response);

                    return;
                }

                if (path.Equals(
                    DeactivationPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    HandleDeactivation(
                        context,
                        response);
                    return;
                }

                WriteResponse(
                    response,
                    HttpStatusCode.NotFound,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "مسیر API مورد نظر پیدا نشد."
                    });
            }
            catch (Exception ex)
            {
                // ثبت خطا (در سرویس وارد Event Log می‌شود)
                System.Diagnostics.Trace.TraceError(ex.ToString());

                WriteResponse(
                    response,
                    HttpStatusCode.InternalServerError,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "خطای داخلی سرور رخ داد."
                    });
            }
        }

        private void HandleActivation(
            HttpListenerContext context,
            HttpListenerResponse response)
        {
            if (!context.Request.HttpMethod
                .Equals(
                    "POST",
                    StringComparison.OrdinalIgnoreCase))
            {
                WriteResponse(
                    response,
                    HttpStatusCode.MethodNotAllowed,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "فقط درخواست POST مجاز است."
                    });

                return;
            }

            LicenseActivationRequest request =
                ReadRequest<LicenseActivationRequest>(
                    context.Request);

            if (request == null)
            {
                WriteResponse(
                    response,
                    HttpStatusCode.BadRequest,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "اطلاعات درخواست معتبر نیست."
                    });

                return;
            }

            string ipAddress =
                context.Request.RemoteEndPoint
                    ?.Address
                    ?.ToString();

            ActivationResult activationResult =
                _activationService.Activate(
                    request.LicenseKey,
                    request.DeviceFingerprint,
                    request.MachineName,
                    request.OperatingSystem,
                    request.ApplicationVersion,
                    ipAddress);

            LicenseActivationResponse apiResponse =
                CreateActivationResponse(
                    request,
                    activationResult);

            HttpStatusCode statusCode =
                activationResult.Success
                    ? HttpStatusCode.OK
                    : HttpStatusCode.BadRequest;

            WriteResponse(
                response,
                statusCode,
                apiResponse);
        }

        private void HandleValidation(
            HttpListenerContext context,
            HttpListenerResponse response)
        {
            if (!context.Request.HttpMethod
                .Equals(
                    "POST",
                    StringComparison.OrdinalIgnoreCase))
            {
                WriteResponse(
                    response,
                    HttpStatusCode.MethodNotAllowed,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "فقط درخواست POST مجاز است."
                    });

                return;
            }

            LicenseValidationRequest request =
                ReadRequest<LicenseValidationRequest>(
                    context.Request);

            if (request == null)
            {
                WriteResponse(
                    response,
                    HttpStatusCode.BadRequest,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "اطلاعات درخواست معتبر نیست."
                    });

                return;
            }

            string ipAddress =
                context.Request.RemoteEndPoint
                    ?.Address
                    ?.ToString();

            LicenseValidationResult validationResult =
                _licenseValidationService.Validate(
                    request.LicenseKey,
                    request.DeviceFingerprint,
                    request.MachineName,
                    request.ApplicationVersion,
                    ipAddress);

            HttpStatusCode statusCode =
                validationResult.Success
                    ? HttpStatusCode.OK
                    : HttpStatusCode.BadRequest;

            WriteResponse(
                response,
                statusCode,
                validationResult);
        }

        // Saves "seen" or the survey answer of a license (POST /api/announcement/answer).
        private void HandleAnnouncementAnswer(
            HttpListenerContext context,
            HttpListenerResponse response)
        {
            if (!context.Request.HttpMethod
                .Equals(
                    "POST",
                    StringComparison.OrdinalIgnoreCase))
            {
                WriteResponse(
                    response,
                    HttpStatusCode.MethodNotAllowed,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "فقط درخواست POST مجاز است."
                    });

                return;
            }

            AnnouncementAnswerRequest request =
                ReadRequest<AnnouncementAnswerRequest>(
                    context.Request);

            if (request == null)
            {
                WriteResponse(
                    response,
                    HttpStatusCode.BadRequest,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "اطلاعات درخواست معتبر نیست."
                    });

                return;
            }

            // null means saved, otherwise the reason.
            string error =
                _announcementService.SaveAnswer(
                    request.LicenseKey,
                    request.DeviceFingerprint,
                    request.AnnouncementId,
                    request.Answer);

            WriteResponse(
                response,
                error == null
                    ? HttpStatusCode.OK
                    : HttpStatusCode.BadRequest,
                new
                {
                    IsSuccess = error == null,
                    Message = error ?? "ثبت شد."
                });
        }

        // Deactivates the device of a license (POST /api/license/deactivate).
        private void HandleDeactivation(
            HttpListenerContext context,
            HttpListenerResponse response)
        {
            if (!context.Request.HttpMethod
                .Equals(
                    "POST",
                    StringComparison.OrdinalIgnoreCase))
            {
                WriteResponse(
                    response,
                    HttpStatusCode.MethodNotAllowed,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "فقط درخواست POST مجاز است."
                    });

                return;
            }

            LicenseValidationRequest request =
                ReadRequest<LicenseValidationRequest>(
                    context.Request);

            if (request == null)
            {
                WriteResponse(
                    response,
                    HttpStatusCode.BadRequest,
                    new
                    {
                        IsSuccess = false,
                        Message =
                            "اطلاعات درخواست معتبر نیست."
                    });

                return;
            }

            string ipAddress =
                context.Request.RemoteEndPoint
                    ?.Address
                    ?.ToString();

            // null means done, otherwise the reason.
            string error =
                _activationService.Deactivate(
                    request.LicenseKey,
                    request.DeviceFingerprint,
                    ipAddress);

            WriteResponse(
                response,
                error == null
                    ? HttpStatusCode.OK
                    : HttpStatusCode.BadRequest,
                new
                {
                    IsSuccess = error == null,
                    Message = error ?? "دستگاه غیرفعال شد."
                });
        }

        private T ReadRequest<T>(
            HttpListenerRequest request)
        {
            using (StreamReader reader =
                new StreamReader(
                    request.InputStream,
                    request.ContentEncoding))
            {
                string json =
                    reader.ReadToEnd();

                if (string.IsNullOrWhiteSpace(
                    json))
                {
                    return default(T);
                }

                return _serializer
                    .Deserialize<T>(
                        json);
            }
        }

        private LicenseActivationResponse
            CreateActivationResponse(
                LicenseActivationRequest request,
                ActivationResult activationResult)
        {
            return new LicenseActivationResponse
            {
                IsSuccess =
                    activationResult.Success,

                IsLicenseActive =
                    activationResult.Success,

                Message =
                    activationResult.Message,

                CustomerName =
                    activationResult.CustomerName,

                LicenseKey =
                    activationResult.LicenseKey
                    ?? request.LicenseKey,

                ExpirationDate =
                    activationResult.ExpirationDate?
                        .ToString(
                            "yyyy-MM-ddTHH:mm:ss")
            };
        }

        private void WriteResponse(
            HttpListenerResponse response,
            HttpStatusCode statusCode,
            object data)
        {
            string json =
                _serializer.Serialize(
                    data);

            byte[] buffer =
                Encoding.UTF8.GetBytes(
                    json);

            response.StatusCode =
                (int)statusCode;

            response.ContentType =
                "application/json";

            response.ContentEncoding =
                Encoding.UTF8;

            response.ContentLength64 =
                buffer.Length;

            try
            {
                using (Stream output =
                    response.OutputStream)
                {
                    output.Write(
                        buffer,
                        0,
                        buffer.Length);
                }
            }
            catch
            {
                response.Close();
            }
        }

        private void AddCorsHeaders(
            HttpListenerResponse response)
        {
            response.Headers[
                "Access-Control-Allow-Origin"] =
                "*";

            response.Headers[
                "Access-Control-Allow-Methods"] =
                "POST, OPTIONS";

            response.Headers[
                "Access-Control-Allow-Headers"] =
                "Content-Type";
        }
    }
}