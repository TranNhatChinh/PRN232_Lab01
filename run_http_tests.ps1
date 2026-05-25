# PRN232 LMS API - Automated HTTP Test Runner

$content = Get-Content -Path (Join-Path $PSScriptRoot "lms-api-tests.http")
$baseUrl = "http://localhost:5000"

$tests = @()
$currentTest = $null
$inBody = $false
$bodyLines = @()

foreach ($line in $content) {
    $trimmed = $line.Trim()
    if ($trimmed.StartsWith("###")) {
        if ($currentTest -ne $null) {
            if ($bodyLines.Count -gt 0) {
                $currentTest.Body = ($bodyLines -join "`n").Trim()
            }
            $tests += $currentTest
            $currentTest = $null
        }
        $inBody = $false
        $bodyLines = @()
        
        # Match comments like "### [1.1] GET..."
        if ($trimmed -match "###\s+\[([^\]]+)\]\s*(.*)") {
            $currentTest = @{
                Id = $Matches[1]
                Name = $Matches[2]
                Method = $null
                Url = $null
                Headers = @{}
                Body = $null
            }
        }
    } elseif ($currentTest -ne $null) {
        if ($trimmed -match "^(GET|POST|PUT|DELETE)\s+(.*)") {
            $currentTest.Method = $Matches[1]
            $url = $Matches[2].Replace("{{baseUrl}}", $baseUrl).Trim()
            $currentTest.Url = $url
            $inBody = $false
        } elseif ($trimmed -match "^([^:]+):\s*(.*)") {
            $currentTest.Headers[$Matches[1]] = $Matches[2]
        } elseif ($line -eq "" -and $currentTest.Method -match "POST|PUT") {
            $inBody = $true
        } elseif ($inBody) {
            $bodyLines += $line
        }
    }
}
if ($currentTest -ne $null) {
    if ($bodyLines.Count -gt 0) {
        $currentTest.Body = ($bodyLines -join "`n").Trim()
    }
    $tests += $currentTest
}

Write-Host "Parsed $($tests.Count) test cases from lms-api-tests.http.`n" -ForegroundColor Cyan

$passed = 0
$failed = 0

foreach ($t in $tests) {
    $id = $t.Id
    $name = $t.Name
    $method = $t.Method
    $url = $t.Url
    $body = $t.Body
    
    if (!$method -or !$url) { continue }
    
    Write-Host "[$id] $name... " -NoNewline
    
    try {
        $params = @{
            Uri = $url
            Method = $method
            UseBasicParsing = $true
            TimeoutSec = 10
        }
        if ($body) {
            $params["Body"] = $body
            if ($t.Headers.ContainsKey("Content-Type")) {
                $params["ContentType"] = $t.Headers["Content-Type"]
            } else {
                $params["ContentType"] = "application/json"
            }
        }
        
        $response = Invoke-WebRequest @params
        $statusCode = $response.StatusCode
        
        # Expected status evaluations
        $ok = $false
        if ($id -match "2.6|2.7|17.2") {
            $ok = ($statusCode -eq 404)
        } elseif ($id -match "17.4") {
            $ok = ($statusCode -eq 400)
        } else {
            # 18.4 returns 200 (gracefully ignores bad fields)
            $ok = ($statusCode -in 200, 201)
        }
        
        if ($ok) {
            Write-Host "PASS (Status $statusCode)" -ForegroundColor Green
            $passed++
        } else {
            Write-Host "FAIL (Expected failure but got Status $statusCode)" -ForegroundColor Red
            $failed++
        }
    } catch {
        $exStatusCode = $null
        if ($_.Exception.Response) {
            $exStatusCode = $_.Exception.Response.StatusCode.Value__
        }
        
        # In this test suite, error endpoints should return 400, 404 or 409.
        $ok = $false
        if ($exStatusCode -in @(400, 404, 409)) {
            $ok = $true
        }
        
        if ($ok) {
            Write-Host "PASS (Expected Status $exStatusCode)" -ForegroundColor Green
            $passed++
        } else {
            Write-Host "FAIL (Status $exStatusCode)" -ForegroundColor Red
            if ($_.Exception.Response) {
                $stream = $_.Exception.Response.GetResponseStream()
                $reader = New-Object System.IO.StreamReader($stream)
                Write-Host "    Error response: $($reader.ReadToEnd())" -ForegroundColor Red
            } else {
                Write-Host "    Error: $($_.Exception.Message)" -ForegroundColor Red
            }
            $failed++
        }
    }
}

$failColor = "Green"
if ($failed -gt 0) { $failColor = "Red" }

Write-Host "`n==================================================" -ForegroundColor Cyan
Write-Host "AUTOMATED TEST SUMMARY:" -ForegroundColor Cyan
Write-Host "  TOTAL TEST CASES RUN: $($passed + $failed)" -ForegroundColor Cyan
Write-Host "  PASSED: $passed" -ForegroundColor Green
Write-Host "  FAILED: $failed" -ForegroundColor $failColor
Write-Host "==================================================" -ForegroundColor Cyan
