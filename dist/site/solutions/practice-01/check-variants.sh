#!/usr/bin/env bash
set -euo pipefail

while read -r quantity price discount expected; do
    actual=$(dotnet run --project src/OrderApp --no-build -- \
        "$quantity" "$price" "$discount")
    if [ "$actual" != "OK $expected" ]; then
        echo "FAIL $quantity $price $discount: $actual, ждали OK $expected"
        exit 1
    fi
    printf '%-3s %-8s %-4s -> %s\n' "$quantity" "$price" "$discount" "$actual"
done <<'EOF'
3 199.90 10 539.73
2 4500.00 5 8550.00
12 45.50 0 546.00
7 89.99 15 535.44
1 12999.99 20 10399.99
4 1250.50 12.5 4376.75
5 640.00 7 2976.00
25 380.40 10 8559.00
9 275.00 0 2475.00
3 99.99 33 200.98
2 3499.00 25 5248.50
6 780.25 15 3979.28
10 59.90 5 569.05
1 24999.00 30 17499.30
8 420.75 20 2692.80
EOF
