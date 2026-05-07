Imports System.Globalization
Imports System.Web.Mvc

Namespace Infrastructure.Mvc
    ''' <summary>Permite enviar decimales con punto (123.45) aunque la cultura del sitio sea es-GT.</summary>
    Public Class FlexibleDecimalModelBinder
        Implements IModelBinder

        Public Function BindModel(controllerContext As ControllerContext, bindingContext As ModelBindingContext) As Object Implements IModelBinder.BindModel
            Dim key = bindingContext.ModelName
            Dim valueResult = bindingContext.ValueProvider.GetValue(key)
            If valueResult Is Nothing Then
                Return DefaultForMissing(bindingContext)
            End If

            Dim raw = valueResult.AttemptedValue
            If String.IsNullOrWhiteSpace(raw) Then
                Return DefaultForEmpty(bindingContext, key)
            End If

            Dim d As Decimal
            Dim ok = Decimal.TryParse(raw.Trim(), NumberStyles.Number Or NumberStyles.AllowThousands, CultureInfo.InvariantCulture, d) OrElse
                     Decimal.TryParse(raw.Trim(), NumberStyles.Number Or NumberStyles.AllowThousands, CultureInfo.CurrentCulture, d)

            If Not ok Then
                bindingContext.ModelState.AddModelError(key, "Usa un número decimal válido, por ejemplo 123.45")
                Return DefaultForParseFailure(bindingContext)
            End If

            Return d
        End Function

        Private Shared Function DefaultForMissing(ctx As ModelBindingContext) As Object
            If ctx.ModelType Is GetType(Decimal?) Then Return Nothing
            Return 0D
        End Function

        Private Shared Function DefaultForEmpty(ctx As ModelBindingContext, key As String) As Object
            If ctx.ModelType Is GetType(Decimal?) Then Return Nothing
            ctx.ModelState.AddModelError(key, "Este campo es obligatorio.")
            Return 0D
        End Function

        Private Shared Function DefaultForParseFailure(ctx As ModelBindingContext) As Object
            If ctx.ModelType Is GetType(Decimal?) Then Return Nothing
            Return 0D
        End Function
    End Class
End Namespace
