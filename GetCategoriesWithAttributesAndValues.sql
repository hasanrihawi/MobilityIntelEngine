SELECT t1.Id as categoryId, t1.Name as categoryName, t2.IsEditionAttribute, t3.Id as attributeNameId, t3.Name as attributeName, t4.Id as attributeValueId, t4.Value as attributeValue
FROM categories t1
INNER JOIN categoryattributes t2 on t1.Id = t2.CategoryId
INNER JOIN attributenames t3 on t2.AttributeNameId = t3.Id
INNER JOIN attributevalues t4 on t3.Id = t4.AttributeNameId