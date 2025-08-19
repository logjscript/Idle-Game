export default function ResourceButton({ handleCall } : {
    handleCall: () => Promise<void>; 
}) {

    return (
        <>
            <button onClick={handleCall}>Click me for an action</button>
        </>
    )
}