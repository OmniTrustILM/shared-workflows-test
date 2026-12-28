package greeting

import "testing"

func TestFor(t *testing.T) {
	for name, want := range map[string]string{"": "Hello", "Ada": "Hello, Ada"} {
		if got := For(name); got != want {
			t.Errorf("For(%q) = %q, want %q", name, got, want)
		}
	}
}

func TestTwice(t *testing.T) {
	if Twice("a") != "aa" {
		t.Fail()
	}
}
