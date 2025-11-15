using System.Collections;
using System.Numerics;

class PiDigits : IEnumerable<int> {
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	
	public IEnumerator<int> GetEnumerator() {
		BigInteger q = 1;
		BigInteger r = 0;
		BigInteger t = 1;
		BigInteger k = 1;
		BigInteger n = 3;
		BigInteger l = 3;

		while(true) {
			if(4 * q + r - t < n * t) {
				yield return (int)n;
				BigInteger nr = 10 * (r - n * t);
				n = (10 * (3 * q + r)) / t - 10 * n;
				q *= 10;
				r = nr;
			} else {
				BigInteger nr = (2 * q + r) * l;
				BigInteger nn = (q * (7 * k + 2) + r * l) / (t * l);
				q *= k;
				t *= l;
				l += 2;
				k += 1;
				r = nr;
				n = nn;
			}
		}
	}
}
