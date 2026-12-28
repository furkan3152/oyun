/* What World/Logic/Coarse.cs leaves of a list of triangles, for phone_budget.py. p: n triangles x 3 x 3, dir: 0..26 the side every triangle looks to, keep: gets 1 for each one that stays. */
#include <math.h>
#include <stdlib.h>
#include <string.h>
#include <stdint.h>
double WIDE = 1, LEAST = .05, THIN = 0;
typedef struct { uint64_t *k; int *v; unsigned m; } Map;
static Map make(int n) { Map h; h.m = 16; while (h.m < (unsigned)n * 2 + 2) h.m *= 2; h.k = malloc(h.m * 8); h.v = malloc(h.m * sizeof(int)); memset(h.v, 255, h.m * sizeof(int)); return h; }
static void drop(Map h) { free(h.k); free(h.v); }
static int *at(Map h, uint64_t k) { unsigned i = (unsigned)((k * 11400714819323198485ull) >> 32) & (h.m - 1); while (h.v[i] >= 0 && h.k[i] != k) i = (i + 1) & (h.m - 1); h.k[i] = k; return h.v + i; }
static int root(int *up, int i) { while (up[i] != i) i = up[i] = up[up[i]]; return i; }
static uint64_t mix(int64_t x, int64_t y, int64_t z) { return ((uint64_t)(x + 1048576) & 2097151) << 42 | ((uint64_t)(y + 1048576) & 2097151) << 21 | ((uint64_t)(z + 1048576) & 2097151); }
static void sub(const float *a, const float *b, double *o) { for (int i = 0; i < 3; i++) o[i] = (double)a[i] - b[i]; }
static double cross(const double *a, const double *b, double *o) { o[0] = a[1] * b[2] - a[2] * b[1]; o[1] = a[2] * b[0] - a[0] * b[2]; o[2] = a[0] * b[1] - a[1] * b[0]; return sqrt(o[0] * o[0] + o[1] * o[1] + o[2] * o[2]); }
static double area(const float *a, const float *b, const float *c) { double e[3], f[3], n[3]; sub(b, a, e); sub(c, a, f); return cross(e, f, n); }
/* one connected piece: l its m triangles. 1 when it worked */
static int join(const float *p, const unsigned char *dir, const int *l, int m, double step, double plane, unsigned char *keep, int *cube, int *best, double *left)
{
    Map corner = make(m * 3), near = make(m * 3), once = make(m); double mid[3] = {0, 0, 0}; int n = 0, ok = 1, stay = 0; int *outer = malloc(m * 3 * sizeof(int)); *left = 0;
    for (int i = 0; i < m; i++) for (int k = 0; k < 9; k++) mid[k % 3] += p[l[i] * 9 + k]; for (int k = 0; k < 3; k++) mid[k] /= m * 3;
#define FAR(q) ((p[(q) * 3] - mid[0]) * (p[(q) * 3] - mid[0]) + (p[(q) * 3 + 1] - mid[1]) * (p[(q) * 3 + 1] - mid[1]) + (p[(q) * 3 + 2] - mid[2]) * (p[(q) * 3 + 2] - mid[2]))
#define GAP(a, b) (pow(p[(a) * 3] - p[(b) * 3], 2) + pow(p[(a) * 3 + 1] - p[(b) * 3 + 1], 2) + pow(p[(a) * 3 + 2] - p[(b) * 3 + 2], 2))
    for (int i = 0; i < m; i++) for (int k = 0; k < 3; k++) { int q = l[i] * 3 + k; int *c = at(corner, mix(floor(p[q * 3] / step), floor(p[q * 3 + 1] / step), floor(p[q * 3 + 2] / step))); if (*c < 0) { *c = n; outer[n++] = q; } else if (FAR(q) > FAR(outer[*c]) + 1e-9) outer[*c] = q; cube[i * 3 + k] = *c; }
    for (int i = 0; i < m; i++) for (int k = 0; k < 3; k++) { int q = l[i] * 3 + k; int *c = at(near, (uint64_t)cube[i * 3 + k] << 8 | dir[l[i]]); if (*c < 0 || GAP(q, outer[cube[i * 3 + k]]) < GAP(*c, outer[cube[i * 3 + k]])) *c = q; }
    for (int i = 0; i < m && ok; i++)
    {
        int a = cube[i * 3], b = cube[i * 3 + 1], c = cube[i * 3 + 2]; keep[l[i]] = 0; if (a == b || b == c || c == a) continue; int x[3]; double e[3], f[3], u[3]; for (int k = 0; k < 3; k++) x[k] = *at(near, (uint64_t)cube[i * 3 + k] << 8 | dir[l[i]]); const float *o = p + l[i] * 9; sub(o + 3, o, e); sub(o + 6, o, f);
        if (fmax(e[0] * e[0] + e[1] * e[1] + e[2] * e[2], f[0] * f[0] + f[1] * f[1] + f[2] * f[2]) > 36 * step * step) { double w = cross(e, f, u), h[3]; for (int k = 0; k < 3; k++) h[k] = f[k] - e[k]; double wide = w * w / fmax(h[0] * h[0] + h[1] * h[1] + h[2] * h[2], fmax(e[0] * e[0] + e[1] * e[1] + e[2] * e[2], f[0] * f[0] + f[1] * f[1] + f[2] * f[2])); if (wide > WIDE * WIDE * step * step) for (int k = 0; k < 3 && w > 1e-12; k++) { double g[3]; sub(p + x[k] * 3, o, g); if (fabs(g[0] * u[0] + g[1] * u[1] + g[2] * u[2]) / w > plane) ok = 0; } }
        int s = x[0] < x[1] && x[0] < x[2] ? 0 : x[1] < x[2] && x[1] < x[0] ? 1 : 2; int *t = at(once, (uint64_t)x[s] * 1000003ull * 1000003ull ^ (uint64_t)x[(s + 1) % 3] * 1000003ull ^ x[(s + 2) % 3]); if (*t >= 0) continue; *t = 1; keep[l[i]] = 1; stay++; *left += area(p + x[0] * 3, p + x[1] * 3, p + x[2] * 3);
    }
    drop(corner); drop(near); drop(once); free(outer); return ok && stay < m;
}
int less(const float *p, const unsigned char *dir, int n, double step, double plane, double lose, unsigned char *keep)
{
    int *up = malloc(n * sizeof(int)), *next = malloc(n * sizeof(int)), *last = malloc(n * sizeof(int)), *l = malloc(n * sizeof(int)), *cube = malloc(n * 3 * sizeof(int)), *best = 0, sum = 0; Map same = make(n * 3);
    for (int i = 0; i < n; i++) up[i] = i; for (int i = 0; i < n * 3; i++) { int *c = at(same, mix(llround(p[i * 3] * 5000.), llround(p[i * 3 + 1] * 5000.), llround(p[i * 3 + 2] * 5000.))); if (*c < 0) *c = i / 3; else { int a = root(up, *c), b = root(up, i / 3); if (a != b) up[a > b ? a : b] = a > b ? b : a; } }
    for (int i = 0; i < n; i++) next[i] = -1, last[i] = -1; for (int i = 0; i < n; i++) { int r = root(up, i); if (r != i) { int e = last[r] < 0 ? r : last[r]; next[e] = i; last[r] = i; } keep[i] = 1; }
    for (int r = 0; r < n; r++)
    {
        if (root(up, r) != r) continue; int m = 0; double lo[3] = {1e9, 1e9, 1e9}, hi[3] = {-1e9, -1e9, -1e9}, whole = 0, left; for (int i = r; i >= 0; i = next[i]) { l[m++] = i; whole += area(p + i * 9, p + i * 9 + 3, p + i * 9 + 6); for (int k = 0; k < 9; k++) { lo[k % 3] = fmin(lo[k % 3], p[i * 9 + k]); hi[k % 3] = fmax(hi[k % 3], p[i * 9 + k]); } }
        double a_ = hi[0] - lo[0], b_ = hi[1] - lo[1], c_ = hi[2] - lo[2], middle = fmax(fmin(a_, b_), fmin(fmax(a_, b_), c_)); if (middle < THIN * step) { for (int i = 0; i < m; i++) keep[l[i]] = 0; continue; }
        if (sqrt(pow(hi[0] - lo[0], 2) + pow(hi[1] - lo[1], 2) + pow(hi[2] - lo[2], 2)) < step * lose) { for (int i = 0; i < m; i++) keep[l[i]] = 0; continue; } int done = 0;
        if (m > 12) for (double s = step; s > step * LEAST && !done; s /= 2) done = join(p, dir, l, m, s, plane > 0 ? plane : s * .1, keep, cube, best, &left) && left >= whole * .8; if (!done) for (int i = 0; i < m; i++) keep[l[i]] = 1;
    }
    for (int i = 0; i < n; i++) sum += keep[i]; drop(same); free(up); free(next); free(last); free(l); free(cube); return sum;
}
