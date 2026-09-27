SELECT
    t.id::text as "Id",
    t.type_transaction_id::text as "TypeTransactionId",
    t.account_id::text as "AccountId",
    t.amount as "Amount",
    t.create_at as "CreateAt"
FROM transactions as t
WHERE t.user_id = @userId