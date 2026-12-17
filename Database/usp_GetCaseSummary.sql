CREATE PROCEDURE dbo.usp_GetCaseSummary @CaseId INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.ID AS EvidenceItemId, e.Description, ce.FromPerson, ce.ToPerson, ce.Reason, ce.OccurredAt
    FROM dbo.EvidenceItems e
    LEFT JOIN dbo.CustodyEvents ce ON ce.EvidenceItemId = e.ID
    WHERE e.CaseId = @CaseId
    ORDER BY e.ID, ce.OccurredAt;
END