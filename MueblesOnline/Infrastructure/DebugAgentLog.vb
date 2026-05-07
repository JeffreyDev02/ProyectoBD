Imports System.IO
Imports System.Linq
Imports System.Web.Hosting
Imports System.Web.Mvc
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Namespace Infrastructure
    ''' <summary>Razonamiento debug sesión b44066: NDJSON en debug-b44066.log (workspace padre).</summary>
    Public Module DebugAgentLog
        Public Sub AppendProductCreateDiagnostic(modelState As ModelStateDictionary, phase As String, hypothesisId As String)
            ' #region agent log
            Try
                Dim basePath = HostingEnvironment.ApplicationPhysicalPath
                If String.IsNullOrEmpty(basePath) Then Return
                Dim logPath = Path.GetFullPath(Path.Combine(basePath, "..", "debug-b44066.log"))
                Dim errArr As New JArray()
                For Each kv In modelState
                    Dim msEntry = kv.Value
                    If msEntry Is Nothing OrElse msEntry.Errors Is Nothing OrElse msEntry.Errors.Count = 0 Then Continue For
                    Dim key = kv.Key
                    For Each mex As ModelError In msEntry.Errors
                        Dim m = If(String.IsNullOrWhiteSpace(mex.ErrorMessage),
                            If(mex.Exception Is Nothing, "", mex.Exception.Message),
                            mex.ErrorMessage)
                        If m IsNot Nothing AndAlso m.Length > 200 Then m = m.Substring(0, 200)
                        errArr.Add(New JObject From {
                            {"key", If(key, "")},
                            {"message", If(m, "")}
                        })
                    Next
                Next
                Dim line = New JObject From {
                    {"sessionId", "b44066"},
                    {"hypothesisId", hypothesisId},
                    {"location", "ProductsAdminController.Create"},
                    {"message", phase},
                    {"data", New JObject From {{"modelErrorCount", errArr.Count}, {"errors", errArr}}},
                    {"timestamp", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}
                }
                File.AppendAllText(logPath, line.ToString(Formatting.None) & vbLf)
            Catch
            End Try
            ' #endregion
        End Sub

        Public Sub AppendProductCreateOracle(code As Integer, message As String, hypothesisId As String)
            ' #region agent log
            Try
                Dim basePath = HostingEnvironment.ApplicationPhysicalPath
                If String.IsNullOrEmpty(basePath) Then Return
                Dim logPath = Path.GetFullPath(Path.Combine(basePath, "..", "debug-b44066.log"))
                Dim safe = If(message, "")
                If safe.Length > 300 Then safe = safe.Substring(0, 300)
                Dim line = New JObject From {
                    {"sessionId", "b44066"},
                    {"hypothesisId", hypothesisId},
                    {"location", "ProductsAdminController.Create"},
                    {"message", "oracle-create-product"},
                    {"data", New JObject From {
                        {"code", code},
                        {"messageTrimmed", safe}
                    }},
                    {"timestamp", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}
                }
                File.AppendAllText(logPath, line.ToString(Formatting.None) & vbLf)
            Catch
            End Try
            ' #endregion
        End Sub
    End Module
End Namespace
