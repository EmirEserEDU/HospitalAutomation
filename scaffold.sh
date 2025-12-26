#!/bin/bash

# .env dosyasından parametreleri oku
export $(grep -v '^#' .env | xargs)

# ---------------------------------------------------------
# LOCALDB İÇİN ÖZEL BAĞLANTI AYARI
# ---------------------------------------------------------
# LocalDB port kullanmaz. Bu yüzden Connection String'de
# virgül ve port numarasını sildik.
# Server=(localdb)\mssqllocaldb şeklinde olmalı.

# Windows Auth (Integrated Security) ile bağlantı:
CONN_STR="Server=$DB_HOST;Database=$DB_NAME;Integrated Security=True;TrustServerCertificate=True;"

echo "--------------------------------------------------"
echo "Hedef Veritabanı: $DB_NAME"
echo "Sunucu Adresi   : $DB_HOST"
echo "--------------------------------------------------"

# Scaffold komutunu çalıştır (tırnak işaretleri bash'te backslash sorununu çözer)
dotnet ef dbcontext scaffold "$CONN_STR" Microsoft.EntityFrameworkCore.SqlServer \
  -o Data \
  --context-dir Data/Context \
  --context $CONTEXT_NAME \
  --context-namespace "Entities.Data.Context" \
  -f \
  --namespace "Entities.Data" \
  --project Entities