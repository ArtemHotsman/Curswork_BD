# Curswork_BD backup

`Curswork_BD.bak` is a compressed full SQL Server backup. It contains the database schema and all records, including the coursework test data.

## Restore in SSMS

1. Download `Curswork_BD.bak` from this folder.
2. In SQL Server Management Studio, right-click **Databases** and choose **Restore Database...**.
3. Select **Device**, browse to the downloaded `.bak` file, then start the restore.

This backup was created on SQL Server 2025 (17.x). SQL Server backups can be restored to the same or a newer SQL Server version, but not to an older version.
