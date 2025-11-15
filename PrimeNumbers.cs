using System.Collections;

class PrimeNumbers : IEnumerable<int> {
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	
	public IEnumerator<int> GetEnumerator() {
		int n = 2;
		while(true) {
			if(IsPrime(n))
				yield return n;

			n += 1;
		}
	}

	bool IsPrime(int n) {
		for(int i = 2; i <= Math.Sqrt(n) + 1; i++) {
			if(n % i == 0)
				return false;
		}
		return true;
	}
}
