import { useState } from 'react'
import ResourceButton from './components/ResourceButton';
import type { Action } from './types/action';

export default function App() {
  const [call, setCall] = useState<Action | null>(null);

  const handleCall = async () => {
    try {
      const response = await fetch("https://localhost:7216/players/1/action");

      if (!response.ok) {
        throw new Error("Http error");
        
      }
      const data = await response.json();
      const transformedData : Action = {
        Skill: data.skill,
        ResourceType: data.resourceType,
        Equipment: data.equipment
      }
      setCall(transformedData);

    } catch (err) {
      setCall(null);
    }
  } 

  return (
    <>
        <ResourceButton handleCall={handleCall}/>
        <div className='text-3xl text-red-600'>
        {
          call ? (
            <>
              <div>{call.Skill}</div>
              <div>{call.ResourceType}</div>
              <div>{call.Equipment}</div>
            </>
          ) : (
            <div>No data</div>
          )
        }
        </div>
    </>
  )
}
