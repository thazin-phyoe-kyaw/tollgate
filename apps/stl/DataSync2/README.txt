-- HQ
symadmin -e hq create-sym-tables
symadmin -e hq open-registration remote-office remote-office-001


-- Remote
symadmin -e remote-office create-sym-tables
symadmin -e remote-office sync


-- on both machines
sym_service start


sym_service start -e hq-local
sym_service start -e remote-local


-- JDBC Driver
https://github.com/microsoft/mssql-jdbc/releases


C:\symmetric-server\bin\symadmin.bat -e hq-local open-registration remote remote-001


manual initial load
C:\symmetric-server\bin\symadmin.bat -e remote-local reload-table --force person --node hq-001
