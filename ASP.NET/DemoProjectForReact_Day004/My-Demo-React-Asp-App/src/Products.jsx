
import React, { useState, useEffect } from "react";
import axios from "axios";

function Products() {
    const [Products, setProducts] = useState([]);

    useEffect(() => {
        fetchProducts();
    }, []);

    const fetchProducts = async () => {
        try {
            const response = await axios.get("https://localhost:7209/api/Products");
            setProducts(response.data);
        } catch (error) {
            console.log("Error fetching products:", error);
        }
    };

    return (
        <>
            <div>Product List</div>
            <ul>
                {Products.map(product => (
                    <li key={product.productId}>
                        {product.productName} - ${product.productPrice}
                    </li>
                ))}
            </ul>
        </>
    );
}

export default Products;
