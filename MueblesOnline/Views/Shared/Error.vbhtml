@Code
    ViewData("Title") = UiStrings.Text("Error_PageTitle")
End Code
<!DOCTYPE html>
<html>
<head>
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width" />
    <title>@UiStrings.Text("Error_PageTitle")</title>
</head>
<body>
    <hgroup>
        <h1>@UiStrings.Text("Error_Heading")</h1>
        <h2>@UiStrings.Text("Error_Subheading")</h2>
    </hgroup>
</body>
</html>
