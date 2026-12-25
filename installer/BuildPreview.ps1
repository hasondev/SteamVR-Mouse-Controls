$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$images=@{}
foreach($n in 'mouse','mouse-routing','dashboard','windows','desktop'){
    $images[$n]='data:image/png;base64,'+[Convert]::ToBase64String([IO.File]::ReadAllBytes("$root\docs\$n.png"))
}
$html=Get-Content "$PSScriptRoot\Preview.template.html" -Raw
$doc=ConvertTo-Json -InputObject (Get-Content "$root\README.md" -Raw) -Compress -EscapeHandling EscapeHtml
$html.Replace('__IMAGES__',($images|ConvertTo-Json -Compress)).Replace('__MARKDOWN__',$doc) |Set-Content "$root\Preview.html" -Encoding utf8NoBOM
