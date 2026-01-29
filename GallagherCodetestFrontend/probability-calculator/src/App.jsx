import { useState } from "react";
import { calculateProbability } from "./services/calculateProbabilityService";

function App() {
  const [a, setA] = useState("");
  const [b, setB] = useState("");
  const [operation, setOperation] = useState("CombinedWith");
  const [result, setResult] = useState(null);
  const [errors, setErrors] = useState({});

  const validate = () => {
    const newErrors = {};
    if (a === "" || isNaN(a) || a < 0 || a > 1) {
      newErrors.a = "Must be a number between 0 and 1";
    }
    if (b === "" || isNaN(b) || b < 0 || b > 1) {
      newErrors.b = "Must be a number between 0 and 1";
    }
    if (!operation) {
      newErrors.operation = "Operation is required";
    }

    setErrors(newErrors);

    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!validate()) return;

    try {
      const response = await calculateProbability({ a: parseFloat(a), b: parseFloat(b), operation });
      console.log(response,"try");
      setResult(response);
    } catch (err) {
      alert("API error");
    }
  };

  return (
    <div className="container m-auto vh-100 d-flex justify-content-center align-items-center">
      <div className="card p-4 shadow mx-auto" style={{ maxWidth: "400px" }}>
        <h2 className="card-title text-center mb-4">Probability Calculator</h2>

        <form onSubmit={handleSubmit}>
          <div className="mb-3">
            <label className="form-label">P(A)</label>
            <input
              type="number"
              step="0.01"
              className="form-control"
              value={a}
              onChange={(e) => setA(e.target.value)}
            />
            {errors.a && <div className="text-danger small mt-1">{errors.a}</div>}
          </div>

          <div className="mb-3">
            <label className="form-label">P(B)</label>
            <input
              type="number"
              step="0.01"
              className="form-control"
              value={b}
              onChange={(e) => setB(e.target.value)}
            />
            {errors.b && <div className="text-danger small mt-1">{errors.b}</div>}
          </div>

          <div className="mb-3">
            <label className="form-label">Operation</label>
            <select
              className="form-select"
              value={operation}
              onChange={(e) => setOperation(e.target.value)}
            >
              <option value="CombinedWith">CombinedWith</option>
              <option value="Either">Either</option>
            </select>
            {errors.operation && <div className="text-danger small mt-1">{errors.operation}</div>}
          </div>

          <button type="submit" className="btn btn-primary w-100">
            Calculate
          </button>
        </form>

        {result !== null && (
          <div className="alert alert-success mt-4 text-center">
            Result: {result}
          </div>
        )}
      </div>
    </div>
  );
}

export default App;
