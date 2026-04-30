dotnet test --filter "TestCategory=Smoke"
dotnet test --logger "html;LogFileName=TestReport.html"
dotnet test --filter "Name=EnterContactInfo"
