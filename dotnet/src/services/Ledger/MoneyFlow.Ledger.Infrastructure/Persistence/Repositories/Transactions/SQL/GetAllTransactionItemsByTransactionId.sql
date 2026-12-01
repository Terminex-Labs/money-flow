SELECT 
    ti.id::text AS "Id",
    ti.transaction_id::text AS "TransactionId",
    ti.name AS "Name",
    ti.quantity AS "Quantity",
    ti.price AS "Price",
    ti.total AS "Total"
FROM transaction_items AS ti
WHERE ti.transaction_id = @transactionId