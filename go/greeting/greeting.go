// Package greeting builds greetings.
package greeting

// For returns a greeting for the name, or a general one without a name.
func For(name string) string {
	if name == "" {
		return "Hello"
	}
	return "Hello, " + name
}
// Trial: own branch.
