SELECT
    t.id::text AS "Id",
    t.transaction_type::text AS "TransactionType",
    t.type_transaction_id::text AS "TypeTransactionId",
    t.amount AS "Amount",
    t.create_at AS "CreateAt",
    t.comment AS "Comment",
    t.account_id::text AS "AccountId",
    t.from_account_id::text AS "FromAccountId",
    t.to_account_id::text AS "ToAccountId",
    
    CASE 
        WHEN EXISTS(SELECT 1 FROM transaction_items ti WHERE ti.transaction_id = t.id)
        THEN true
        ELSE false
    END AS "HasItems"

FROM transactions AS t
WHERE t.user_id = @userId
AND t.id = @transactionId