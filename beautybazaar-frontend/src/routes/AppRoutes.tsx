import { BrowserRouter, Routes, Route } from "react-router-dom";
import Home from "../pages/Home";
import About from "../pages/About";
import Navbar from "../components/Navbar";
import Footer from "../components/Footer";


export default function AppRouter() {
return (
<BrowserRouter>
<Navbar />
<main className="p-4">
<Routes>
<Route path="/" element={<Home />} />
<Route path="/about" element={<About />} />
</Routes>
</main>
<Footer />
</BrowserRouter>
);
}