-- 1. Диспетчер видит новые заявки, начиная с последней.
SELECT number, title, status, created_at
FROM repair_requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. Журнал участка № 7 в хронологическом порядке.
SELECT number, title, created_at
FROM repair_requests
WHERE site_id = 7
ORDER BY created_at ASC;

-- 3. Название участка берём из справочника для каждой заявки.
SELECT r.number, r.title, s.name AS site_name, r.status
FROM repair_requests AS r
JOIN sites AS s ON s.id = r.site_id
ORDER BY r.created_at DESC;

-- 4. Сводка для главного инженера по всем статусам.
SELECT status, COUNT(*) AS count
FROM repair_requests
GROUP BY status
ORDER BY status;
