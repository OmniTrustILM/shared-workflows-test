/** Returns the value, or the nearer bound when it is outside of them. */
export function clamp(value: number, low: number, high: number): number {
  if (value < low) {
    return low;
  }
  return value > high ? high : value;
}

/** Tells whether the value is within the bounds. */
export function within(value: number, low: number, high: number): boolean {
  return clamp(value, low, high) === value;
}
