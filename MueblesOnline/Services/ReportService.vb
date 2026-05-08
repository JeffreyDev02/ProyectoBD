Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class ReportService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Function SalesByType(startDate As Date, endDate As Date, city As String, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_VENTAS_DIARIAS_TIPO",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_CIUDAD", OracleDbType.Varchar2, city, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function TopProduct(startDate As Date, endDate As Date, city As String, furnitureType As String, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_PRODUCTO_MAS_VENDIDO",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_CIUDAD", OracleDbType.Varchar2, city, ParameterDirection.Input)
                    cmd.Parameters.Add("P_TIPO_MUEBLE", OracleDbType.Varchar2, furnitureType, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function PurchasesByClient(userId As Integer, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_COMPRAS_POR_CLIENTE",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function CashClosures(ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_CIERRE_CAJAS",
                Sub(cmd)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function MarketingBase(startDate As Date, endDate As Date, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_MARKETING_BASE",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function MarketingLtv(startDate As Date, endDate As Date, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_MARKETING_LTV",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function MarketingActivity(startDate As Date, endDate As Date, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_MARKETING_ACTIVIDAD",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function MarketingRetention(startDate As Date, endDate As Date, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_MARKETING_RETENCION",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function MarketingCohort(startDate As Date, endDate As Date, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_MARKETING_COHORTE",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function

        Public Function MarketingRemarketing(startDate As Date, endDate As Date, ByRef code As Integer, ByRef message As String) As DataTable
            Return _executor.ExecuteReader(
                "PKG_MUE_REPORTE.PR_MARKETING_REMARKETING",
                Sub(cmd)
                    cmd.Parameters.Add("P_FECHA_INICIO", OracleDbType.Date, startDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_FECHA_FIN", OracleDbType.Date, endDate, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )
        End Function
    End Class
End Namespace
