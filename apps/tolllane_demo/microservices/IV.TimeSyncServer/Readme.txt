sc create "IV.TimeSynchronizer" binPath= "C:\Path\To\YourService.exe" DisplayName= "IV.TimeSynchronizer" start= auto
sc config "IV.TimeSynchronizer" obj= "LocalSystem"
sc start "IV.TimeSynchronizer"