CREATE VIEW dbo.vw_CaseDashboard AS
SELECT c.ID AS CaseId, c.CaseNumber, c.Title, c.Status AS CaseStatus,
       COUNT(e.ID) AS EvidenceCount,
       COALESCE(SUM(CASE WHEN e.Status = 'In Custody' THEN 1 ELSE 0 END), 0) AS InCustodyCount
FROM dbo.Cases c
LEFT JOIN dbo.EvidenceItems e ON e.CaseId = c.ID
GROUP BY c.ID, c.CaseNumber, c.Title, c.Status;