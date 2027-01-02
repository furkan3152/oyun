/* What World/Logic/Coarse.cs leaves of a list of triangles, for phone_budget.py. p: n triangles x 3 x 3, dir: 0..26 the side every triangle looks to, keep: gets 1 for each one that stays. */
#include <math.h>
#include <stdlib.h>
#include <string.h>
#include <stdint.h>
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
        if (fmax(e[0] * e[0] + e[1] * e[1] + e[2] * e[2], f[0] * f[0] + f[1] * f[1] + f[2] * f[2]) > 36 * step * step) { double w = cross(e, f, u), h[3]; for (int k = 0; k < 3; k++) h[k] = f[k] - e[k]; double wide = w * w / fmax(h[0] * h[0] + h[1] * h[1] + h[2] * h[2], fmax(e[0] * e[0] + e[1] * e[1] + e[2] * e[2], f[0] * f[0] + f[1] * f[1] + f[2] * f[2])); if (wide > step * step) for (int k = 0; k < 3 && w > 1e-12; k++) { double g[3]; sub(p + x[k] * 3, o, g); if (fabs(g[0] * u[0] + g[1] * u[1] + g[2] * u[2]) / w > plane) ok = 0; } }
        int s = x[0] < x[1] && x[0] < x[2] ? 0 : x[1] < x[2] && x[1] < x[0] ? 1 : 2; int *t = at(once, (uint64_t)x[s] * 1000003ull * 1000003ull ^ (uint64_t)x[(s + 1) % 3] * 1000003ull ^ x[(s + 2) % 3]); if (*t >= 0) continue; *t = 1; keep[l[i]] = 1; stay++; *left += area(p + x[0] * 3, p + x[1] * 3, p + x[2] * 3);
    }
    drop(corner); drop(near); drop(once); free(outer); return ok && stay < m;
}
int less(const float *p, const unsigned char *dir, int n, double step, double plane, double lose, double thin, unsigned char *keep)
{
    int *up = malloc(n * sizeof(int)), *next = malloc(n * sizeof(int)), *last = malloc(n * sizeof(int)), *l = malloc(n * sizeof(int)), *cube = malloc(n * 3 * sizeof(int)), *best = 0, sum = 0; Map same = make(n * 3);
    for (int i = 0; i < n; i++) up[i] = i; for (int i = 0; i < n * 3; i++) { int *c = at(same, mix(llround(p[i * 3] * 5000.), llround(p[i * 3 + 1] * 5000.), llround(p[i * 3 + 2] * 5000.))); if (*c < 0) *c = i / 3; else { int a = root(up, *c), b = root(up, i / 3); if (a != b) up[a > b ? a : b] = a > b ? b : a; } }
    for (int i = 0; i < n; i++) next[i] = -1, last[i] = -1; for (int i = 0; i < n; i++) { int r = root(up, i); if (r != i) { int e = last[r] < 0 ? r : last[r]; next[e] = i; last[r] = i; } keep[i] = 1; }
    for (int r = 0; r < n; r++)
    {
        if (root(up, r) != r) continue; int m = 0; double lo[3] = {1e9, 1e9, 1e9}, hi[3] = {-1e9, -1e9, -1e9}, whole = 0, left; for (int i = r; i >= 0; i = next[i]) { l[m++] = i; whole += area(p + i * 9, p + i * 9 + 3, p + i * 9 + 6); for (int k = 0; k < 9; k++) { lo[k % 3] = fmin(lo[k % 3], p[i * 9 + k]); hi[k % 3] = fmax(hi[k % 3], p[i * 9 + k]); } }
        double a_ = hi[0] - lo[0], b_ = hi[1] - lo[1], c_ = hi[2] - lo[2], middle = fmax(fmin(a_, b_), fmin(fmax(a_, b_), c_)); if (middle < thin) { for (int i = 0; i < m; i++) keep[l[i]] = 0; continue; }
        if (sqrt(pow(hi[0] - lo[0], 2) + pow(hi[1] - lo[1], 2) + pow(hi[2] - lo[2], 2)) < step * lose) { for (int i = 0; i < m; i++) keep[l[i]] = 0; continue; } int done = 0;
        if (m > 12) for (double s = step; s > step * .05 && !done; s /= 2) done = join(p, dir, l, m, s, plane > 0 ? plane : s * .1, keep, cube, best, &left) && left >= whole * .8; if (!done) for (int i = 0; i < m; i++) keep[l[i]] = 1;
    }
    for (int i = 0; i < n; i++) sum += keep[i]; drop(same); free(up); free(next); free(last); free(l); free(cube); return sum;
}
#define LARGE .8
/* What Fewer.Of leaves of a list of triangles: p n x 3 x 3, cl: colours, id: the point of the mesh each corner is, to: gets for each corner the corner it has become, keep: 1 for each triangle that stays */
typedef struct { double a, b, c, d, e, f, g, h, i, j, w; } Quad;
static void plane(Quad *q, const double *n, double d, double w) { q->a += w * n[0] * n[0]; q->b += w * n[1] * n[1]; q->c += w * n[2] * n[2]; q->d += w * n[0] * n[1]; q->e += w * n[0] * n[2]; q->f += w * n[1] * n[2]; q->g += w * n[0] * d; q->h += w * n[1] * d; q->i += w * n[2] * d; q->j += w * d * d; }
static double off(const Quad *q, const double *v) { double r = q->a * v[0] * v[0] + q->b * v[1] * v[1] + q->c * v[2] * v[2] + 2 * (q->d * v[0] * v[1] + q->e * v[0] * v[2] + q->f * v[1] * v[2] + q->g * v[0] + q->h * v[1] + q->i * v[2]) + q->j; return q->w > 0 ? fabs(r) / q->w : 0; }
typedef struct { double c; int from, to; } Way; typedef struct { int a, b, turn, hem, own, seam; double in[3]; } Edge;
static int cheaper(const void *a, const void *b) { const Way *x = a, *y = b; return x->c < y->c ? -1 : x->c > y->c ? 1 : x->from != y->from ? (x->from < y->from ? -1 : 1) : x->to < y->to ? -1 : x->to > y->to; }
static int nrm(const double *a, const double *b, const double *c, double *o) { double e[3], f[3]; for (int k = 0; k < 3; k++) e[k] = b[k] - a[k], f[k] = c[k] - a[k]; o[0] = e[1] * f[2] - e[2] * f[1]; o[1] = e[2] * f[0] - e[0] * f[2]; o[2] = e[0] * f[1] - e[1] * f[0]; return 1; }
static double dot(const double *a, const double *b) { return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; }
/* the wedge of point b that goes on where wedge w of point a ends: nearly the same normal, and its places in both pictures no further than they are for a step of this length in the triangle w y z. -1: none */
static double hue(const unsigned char *a, const unsigned char *b) { static double r[256]; if (!r[255]) for (int i = 0; i < 256; i++) r[i] = sqrt(i / 255.); double d = 0; for (int k = 0; k < 3; k++) d = fmax(d, fabs(r[a[k]] - r[b[k]])); return d; } /* as the eye takes it: dark paints differ, too */
static int kin(const double *v, const double *wn, const float *wu, const unsigned char *wc, const int *pos, const int *t, const int *start, const int *of, int b, int w, int y, int z, int a)
{
    double way = 0, len = 0, r[2] = {0, 0}, near = 1e9; int best = -1; for (int k = 0; k < 3; k++) way += pow(v[a * 3 + k] - v[b * 3 + k], 2); way = sqrt(way);
    for (int s = 0; s < 2; s++) { int o = s ? z : y; double d = 0, u[2] = {0, 0}; for (int k = 0; k < 3; k++) d += pow(v[a * 3 + k] - v[pos[o] * 3 + k], 2); for (int k = 0; k < 4; k++) u[k / 2] += pow(wu[w * 4 + k] - wu[o * 4 + k], 2); if (d > len) { len = d; r[0] = sqrt(u[0] / d); r[1] = sqrt(u[1] / d); } }
    for (int g = start[b]; g < start[b + 1]; g++) for (int h = 0; h < 3; h++) { int o = t[of[g] * 3 + h]; if (pos[o] != b || dot(wn + o * 3, wn + w * 3) < .5 || hue(wc + o * 3, wc + w * 3) > .07) continue; double u[2] = {0, 0}; for (int k = 0; k < 4; k++) u[k / 2] += pow(wu[w * 4 + k] - wu[o * 4 + k], 2); u[0] = sqrt(u[0]); u[1] = sqrt(u[1]); if (u[0] > 1.6 * r[0] * way + .002 || u[1] > 1.6 * r[1] * way + .002) continue; double s = u[0] + u[1] + 1 - dot(wn + o * 3, wn + w * 3) + hue(wc + o * 3, wc + w * 3); if (s < near) near = s, best = o; }
    return best;
}
/* has point b no wedge of about the colour of w? */
static int other(const unsigned char *wc, const int *pos, const int *t, const int *start, const int *of, int b, int w) { for (int g = start[b]; g < start[b + 1]; g++) for (int h = 0; h < 3; h++) { int o = t[of[g] * 3 + h]; if (pos[o] == b && hue(wc + o * 3, wc + w * 3) <= .07) return 0; } return 1; }
int fewer(const float *p, const signed char *nm, const float *uv, const unsigned char *cl, const int *id, int n, double most, double lose, double thin, double patch, double sheet, int *to, unsigned char *keep)
{
    int m = n * 3, np = 0, *pt = malloc(m * sizeof(int)), *wd = malloc(m * sizeof(int)), *up = malloc(m * sizeof(int)); Map same = make(m); double *v = malloc(m * 3 * sizeof(double));
    for (int i = 0; i < m; i++) { int *c = at(same, mix(llround(p[i * 3] * 5000.), llround(p[i * 3 + 1] * 5000.), llround(p[i * 3 + 2] * 5000.))); if (*c < 0) { *c = np; up[np] = np; for (int k = 0; k < 3; k++) v[np * 3 + k] = p[i * 3 + k]; np++; } pt[i] = *c; } drop(same);
    /* pieces that are too small or too thin are left out */
    for (int i = 0; i < n; i++) for (int k = 1; k < 3; k++) { int a = root(up, pt[i * 3]), b = root(up, pt[i * 3 + k]); if (a != b) up[a > b ? a : b] = a > b ? b : a; }
    double *lo = malloc(np * 6 * sizeof(double)); for (int i = 0; i < np; i++) for (int k = 0; k < 3; k++) lo[i * 6 + k] = 1e9, lo[i * 6 + 3 + k] = -1e9; for (int i = 0; i < np; i++) { int r = root(up, i); for (int k = 0; k < 3; k++) lo[r * 6 + k] = fmin(lo[r * 6 + k], v[i * 3 + k]), lo[r * 6 + 3 + k] = fmax(lo[r * 6 + 3 + k], v[i * 3 + k]); }
    int l = 0, *t = malloc(m * sizeof(int)), *own = malloc(n * sizeof(int)); Map w = make(m); int nw = 0, *first = malloc(m * sizeof(int)); /* a wedge: a point of the mesh; first: a corner that shows it */
    for (int i = 0; i < m; i++) { int *c = at(w, (uint64_t)id[i]); if (*c < 0) { *c = nw; first[nw++] = i; } wd[i] = *c; } drop(w); int *pos = malloc(nw * sizeof(int)); for (int i = 0; i < nw; i++) pos[i] = pt[first[i]];
    for (int i = 0; i < n; i++) { const double *b = lo + root(up, pt[i * 3]) * 6; double x = b[3] - b[0], y = b[4] - b[1], z = b[5] - b[2], mid = fmax(fmin(x, y), fmin(fmax(x, y), z)); keep[i] = 0; if (sqrt(x * x + y * y + z * z) < lose || mid < thin) continue; own[l] = i; for (int k = 0; k < 3; k++) t[l * 3 + k] = wd[i * 3 + k]; l++; }
    double *wn = calloc(nw * 3, sizeof(double)); float *wu = malloc(nw * 4 * sizeof(float)); unsigned char *wc = malloc(nw * 3); for (int i = 0; i < nw; i++) { for (int k = 0; k < 3; k++) wn[i * 3 + k] = nm[first[i] * 3 + k] / 127., wc[i * 3 + k] = cl[first[i] * 3 + k]; for (int k = 0; k < 4; k++) wu[i * 4 + k] = uv[first[i] * 4 + k]; } Quad *q = calloc(np, sizeof(Quad));
    for (int i = 0; i < l; i++) { double u[3]; int a = pos[t[i * 3]], b = pos[t[i * 3 + 1]], c = pos[t[i * 3 + 2]]; nrm(v + a * 3, v + b * 3, v + c * 3, u); double s = sqrt(dot(u, u)); if (s < 1e-14) continue; for (int k = 0; k < 3; k++) u[k] /= s; double d = -dot(u, v + a * 3); plane(q + a, u, d, s / 2); plane(q + b, u, d, s / 2); plane(q + c, u, d, s / 2); q[a].w += s / 2; q[b].w += s / 2; q[c].w += s / 2; }
    int *start = malloc((np + 1) * sizeof(int)), *of = malloc(l * 3 * sizeof(int) + 4), *rim = malloc(np * sizeof(int)), *busy = malloc(np * sizeof(int)), *into = malloc(nw * sizeof(int)); Way *ways = malloc(l * 6 * sizeof(Way) + 16); Edge *edges = malloc(l * 3 * sizeof(Edge) + 16); double limit = most * most;
    for (int pass = 0; pass < 24 && l > 4; pass++)
    {
        /* which triangles meet in each point, and which edges have only one side */
        memset(start, 0, (np + 1) * sizeof(int)); for (int i = 0; i < l * 3; i++) start[pos[t[i]] + 1]++; for (int i = 0; i < np; i++) start[i + 1] += start[i], rim[i] = 0, busy[i] = 0; for (int i = 0; i < l * 3; i++) of[start[pos[t[i]]] + busy[pos[t[i]]]++] = i / 3; memset(busy, 0, np * sizeof(int));
        int c = 0, ne = 0; Map edge = make(l * 3);
        for (int i = 0; i < l * 3; i++)
        {
            int a = pos[t[i]], b = pos[t[i / 3 * 3 + (i + 1) % 3]], o = pos[t[i / 3 * 3 + (i + 2) % 3]], x = a < b ? a : b, y = a < b ? b : a; int *e = at(edge, (uint64_t)x << 32 | (unsigned)y); if (*e < 0) { *e = ne; Edge z = {x, y, 0, 1, a < b ? t[i] : t[i / 3 * 3 + (i + 1) % 3], 0, {0, 0, 0}}; edges[ne++] = z; } Edge *g = edges + *e; g->turn += a < b ? 1 : -1;
            if (pass == 0) { if (hue(wc + g->own * 3, wc + (a < b ? t[i] : t[i / 3 * 3 + (i + 1) % 3]) * 3) > .07) g->seam = 1; double d[3], r[3]; for (int k = 0; k < 3; k++) d[k] = v[y * 3 + k] - v[x * 3 + k], r[k] = v[o * 3 + k] - v[x * 3 + k]; double f = dot(d, r) / (dot(d, d) + 1e-30); for (int k = 0; k < 3; k++) r[k] -= f * d[k]; double s = sqrt(dot(r, r)) + 1e-30; for (int k = 0; k < 3; k++) r[k] /= s; if (g->in[0] == 0 && g->in[1] == 0 && g->in[2] == 0) memcpy(g->in, r, sizeof r); else if (dot(g->in, r) < .5) g->hem = 0; }
        }
        for (int i = 0; i < ne; i++) { Edge *g = edges + i; if (g->turn) rim[g->a]++, rim[g->b]++; if (pass == 0 && (g->hem || g->turn || g->seam)) { double d = -dot(g->in, v + g->a * 3), w = 0; for (int k = 0; k < 3; k++) w += pow(v[g->a * 3 + k] - v[g->b * 3 + k], 2); plane(q + g->a, g->in, d, w * 3); plane(q + g->b, g->in, d, w * 3); } }
        for (int i = 0; i < ne; i++) for (int s = 0; s < 2; s++) { int x = s ? edges[i].b : edges[i].a, y = s ? edges[i].a : edges[i].b; if (rim[x] > 0 && (!edges[i].turn || rim[x] != 2)) continue; double e = off(q + x, v + y * 3); if (e <= limit) ways[c].c = e, ways[c].from = x, ways[c++].to = y; }
        drop(edge); if (!c) break; qsort(ways, c, sizeof(Way), cheaper); int did = 0; for (int i = 0; i < nw; i++) into[i] = i;
        for (int i = 0; i < c; i++)
        {
            int a = ways[i].from, b = ways[i].to, good = 1; if (busy[a] || busy[b]) continue;
            for (int j = start[a]; j < start[a + 1] && good; j++)
            {
                int *x = t + of[j] * 3, k = pos[x[0]] == a ? 0 : pos[x[1]] == a ? 1 : 2, y = into[x[(k + 1) % 3]], z = into[x[(k + 2) % 3]]; if (pos[y] == b || pos[z] == b) continue; if (pos[y] == pos[z] || pos[y] == a || pos[z] == a) continue; double o[3], u[3]; nrm(v + a * 3, v + pos[y] * 3, v + pos[z] * 3, o); nrm(v + b * 3, v + pos[y] * 3, v + pos[z] * 3, u); if (dot(o, u) <= .3 * sqrt(dot(o, o) * dot(u, u))) { good = 0; break; }
                double wide = 0, away = 0, size = sqrt(dot(o, o)) + 1e-30; for (int h = 0; h < 3; h++) { double f = v[pos[y] * 3 + h] - v[a * 3 + h], g = v[pos[z] * 3 + h] - v[a * 3 + h]; wide += fmax(f * f, g * g); away += o[h] / size * (v[b * 3 + h] - v[a * 3 + h]); } if (wide > LARGE * LARGE && size > .5 && fabs(away) > sheet) { good = 0; break; } /* a large face stays in its plane */
                /* a corner whose own side has no edge that leads there takes a point of another side: only where nobody sees it */
                int has = 0; for (int g = start[a]; g < start[a + 1] && !has; g++) { int *r = t + of[g] * 3; for (int h = 0; h < 3; h++) if (r[h] == x[k]) for (int f = 0; f < 3; f++) has |= pos[into[r[f]]] == b; } if (has) continue; if (kin(v, wn, wu, wc, pos, t, start, of, b, x[k], y, z, a) >= 0) continue; double e = 0; for (int h = 0; h < 3; h++) { double f = v[pos[y] * 3 + h] - v[b * 3 + h], g = v[pos[z] * 3 + h] - v[b * 3 + h]; e += fmax(f * f, g * g); } if (e > patch * patch || other(wc, pos, t, start, of, b, x[k]) && e > patch * patch / 16) good = 0;
            }
            if (!good) continue;
            for (int j = start[a]; j < start[a + 1]; j++)
            {
                int *x = t + of[j] * 3, k = pos[x[0]] == a ? 0 : pos[x[1]] == a ? 1 : 2; if (into[x[k]] != x[k]) continue; int best = -1; double near = -9;
                for (int g = start[a]; g < start[a + 1] && best < 0; g++) { int *r = t + of[g] * 3; for (int h = 0; h < 3; h++) if (r[h] == x[k]) for (int f = 0; f < 3; f++) if (pos[into[r[f]]] == b) best = into[r[f]]; }
                if (best < 0) best = kin(v, wn, wu, wc, pos, t, start, of, b, x[k], into[x[(k + 1) % 3]], into[x[(k + 2) % 3]], a);
                if (best < 0) for (int g = start[b]; g < start[b + 1]; g++) for (int h = 0; h < 3; h++) { int r = t[of[g] * 3 + h]; if (pos[r] != b) continue; double s = dot(wn + r * 3, wn + x[k] * 3) / sqrt(dot(wn + r * 3, wn + r * 3) + 1e-30) - 3 * hue(wc + r * 3, wc + x[k] * 3); if (s > near) near = s, best = r; }
                into[x[k]] = best;
            }
            Quad *g = q + b, *f = q + a; g->a += f->a; g->b += f->b; g->c += f->c; g->d += f->d; g->e += f->e; g->f += f->f; g->g += f->g; g->h += f->h; g->i += f->i; g->j += f->j; g->w += f->w; busy[a] = busy[b] = 1; did++;
        }
        if (!did) break; int s = 0; for (int i = 0; i < l; i++) { int a = into[t[i * 3]], b = into[t[i * 3 + 1]], d = into[t[i * 3 + 2]]; if (pos[a] == pos[b] || pos[b] == pos[d] || pos[d] == pos[a]) continue; own[s] = own[i]; t[s * 3] = a; t[s * 3 + 1] = b; t[s * 3 + 2] = d; s++; } l = s; if (did * 50 < l) break;
    }
    for (int i = 0; i < l; i++) { keep[own[i]] = 1; for (int k = 0; k < 3; k++) to[own[i] * 3 + k] = first[t[i * 3 + k]]; }
    free(pt); free(wd); free(up); free(v); free(lo); free(t); free(own); free(first); free(pos); free(wn); free(wu); free(wc); free(q); free(start); free(of); free(rim); free(busy); free(into); free(ways); free(edges); return l;
}
