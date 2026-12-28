package greeting

import "testing"

func TestFor(t *testing.T) {
	for name, want := range map[string]string{"": "Hello", "Ada": "Hello, Ada"} {
		if got := For(name); got != want {
			t.Errorf("For(%q) = %q, want %q", name, got, want)
		}
	}
}

func TestAgain(t *testing.T) {
	if Again("a") != "aa" {
		t.Fail()
	}
}
