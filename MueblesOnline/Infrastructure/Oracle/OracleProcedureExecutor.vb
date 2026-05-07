Imports System.Data
Imports System.Text
Imports Oracle.ManagedDataAccess.Client
Imports Oracle.ManagedDataAccess.Types

Namespace Infrastructure.Oracle
    Public Class OracleProcedureExecutor
        Private ReadOnly _connectionString As String

        Public Sub New(connectionString As String)
            _connectionString = connectionString
        End Sub

        Public Function ExecuteReader(procedureName As String, configure As Action(Of OracleCommand), cursorParamName As String, ByRef code As Integer, ByRef message As String) As DataTable
            Dim table As New DataTable()
            code = 1
            message = "No se ejecutó la operación."

            Using conn As New OracleConnection(_connectionString)
                conn.Open()
                Using cmd As New OracleCommand(procedureName, conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    configure(cmd)

                    Dim outCode As New OracleParameter("O_COD_RET", OracleDbType.Int32, ParameterDirection.Output)
                    Dim outMsg As New OracleParameter("O_MSG", OracleDbType.Varchar2, 4000)
                    outMsg.Direction = ParameterDirection.Output

                    cmd.Parameters.Add(outCode)
                    cmd.Parameters.Add(outMsg)

                    Using adapter As New OracleDataAdapter(cmd)
                        adapter.Fill(table)
                    End Using

                    code = ParseOracleCode(outCode.Value)
                    message = NormalizeOracleMessage(outMsg.Value)
                End Using
            End Using

            Return table
        End Function

        Public Sub ExecuteNonQuery(procedureName As String, configure As Action(Of OracleCommand), ByRef code As Integer, ByRef message As String)
            code = 1
            message = "No se ejecutó la operación."

            Using conn As New OracleConnection(_connectionString)
                conn.Open()
                Using cmd As New OracleCommand(procedureName, conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    configure(cmd)

                    Dim outCode As New OracleParameter("O_COD_RET", OracleDbType.Int32, ParameterDirection.Output)
                    Dim outMsg As New OracleParameter("O_MSG", OracleDbType.Varchar2, 4000)
                    outMsg.Direction = ParameterDirection.Output

                    cmd.Parameters.Add(outCode)
                    cmd.Parameters.Add(outMsg)
                    cmd.ExecuteNonQuery()

                    code = ParseOracleCode(outCode.Value)
                    message = NormalizeOracleMessage(outMsg.Value)
                End Using

                If code = 0 Then
                    Using commitCmd As New OracleCommand("COMMIT", conn)
                        commitCmd.CommandType = CommandType.Text
                        commitCmd.ExecuteNonQuery()
                    End Using
                Else
                    Using rollbackCmd As New OracleCommand("ROLLBACK", conn)
                        rollbackCmd.CommandType = CommandType.Text
                        rollbackCmd.ExecuteNonQuery()
                    End Using
                End If
            End Using
        End Sub

        Private Shared Function NormalizeOracleMessage(raw As Object) As String
            If raw Is Nothing OrElse raw Is DBNull.Value Then
                Return String.Empty
            End If

            Dim s = Convert.ToString(raw)
            If String.IsNullOrEmpty(s) OrElse Not LooksLikeUtf8MisreadAsLatin1(s) Then
                Return s
            End If

            Try
                Dim latin1 = Encoding.GetEncoding("ISO-8859-1")
                Dim bytes = latin1.GetBytes(s)
                Return Encoding.UTF8.GetString(bytes)
            Catch
                Return s
            End Try
        End Function

        Private Shared Function LooksLikeUtf8MisreadAsLatin1(s As String) As Boolean
            Return s.IndexOf("Ã"c) >= 0 OrElse s.IndexOf("Â"c) >= 0
        End Function

        Private Function ParseOracleCode(rawValue As Object) As Integer
            If rawValue Is Nothing OrElse rawValue Is DBNull.Value Then
                Return 1
            End If

            If TypeOf rawValue Is OracleDecimal Then
                Return DirectCast(rawValue, OracleDecimal).ToInt32()
            End If

            Return Convert.ToInt32(rawValue)
        End Function
    End Class
End Namespace
