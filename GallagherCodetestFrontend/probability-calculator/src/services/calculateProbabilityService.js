import { API_BASE_URL, API_ENDPOINTS } from "../constants";

export async function calculateProbability(values) {
  const method =
    values.operation === "CombinedWith" ? 0 : 1;

  const response = await fetch(
    `${API_BASE_URL}${API_ENDPOINTS.CALCULATE_PROBABILITY}`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        probA: parseFloat(values.a),
        probB: parseFloat(values.b),
        CalulationMethod: method,
      }),
    }
  );

  if (!response.ok) {
    throw new Error("Calculation failed");
  }

  return await response.json();
}
