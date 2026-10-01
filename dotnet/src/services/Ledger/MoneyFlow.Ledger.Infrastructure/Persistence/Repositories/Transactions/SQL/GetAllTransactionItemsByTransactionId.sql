SELECT 
    ti.id::text AS "Id",
    ti.transaction_id::text AS "TransactionId",
    ti.name AS "Name",
    ti.price AS "Price",
    ti.quantity AS "Quantity"
FROM transaction_items AS ti
WHERE ti.transaction_id = @transactionId