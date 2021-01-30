SELECT LastStatus as Status, COUNT(*) as COUNT 
FROM Links l
Where IsDeleted = 0 {0}
GROUP by lastStatus
ORDER by lastStatus