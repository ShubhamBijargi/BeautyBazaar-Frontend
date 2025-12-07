import { Link } from "react-router-dom";


export default function Navbar() {
return (
<nav className="bg-white shadow p-4 flex justify-between items-center">
<h1 className="text-xl font-bold">Starter</h1>
<div className="space-x-4">
<Link to="/" className="hover:text-blue-600">Home</Link>
<Link to="/about" className="hover:text-blue-600">About</Link>
</div>
</nav>
);
}