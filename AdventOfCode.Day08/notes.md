# Notes

## Length of the (added) string:

- Step 0: 0
- Step 1: 0 + 1 = 1
- Step 2: 1 + 2 = 3
- Step 3: 3 + 3 = 6
- Step 4: 6 + 4 = 10
- Step n: (step n - 1) + n


→ F(n) = F(n - 1) + n  
→ F(n) = ∑ (k=1, n) k = n(n + 1) / 2  
→ n = (sqrt(8 * F(n) + 1) - 1) / 2  
https://en.wikipedia.org/wiki/Triangular_number
