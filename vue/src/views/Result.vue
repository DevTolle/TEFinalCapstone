<template>
  <div class="result ">
      <div class="card" >
        <h1 id="score">Your score is: {{calculateResult}}%</h1>
        <h5>Total correct: {{$store.state.result.amountCorrect}}</h5>
        <h5>Total answered: {{$store.state.result.amountAnswered}}</h5>
        <div class="btn-container">
            <button class="btn card-btn" v-on:click="goHome">Go home</button>
            <button class="btn card-btn" v-on:click="goToDeck">Go to deck</button>
        </div>
      </div>

  </div>
</template>

<script>
export default {
    name: 'result',
    props: [],

    computed: {
        calculateResult(){
            let correct = this.$store.state.result.amountCorrect;
            let total = this.$store.state.result.amountAnswered;

            let average = correct/total;

            return (average.toFixed(2) * 100);
        }
    },
    methods:{
        goHome(){
            this.$router.push({name: "home"})

        },
        goToDeck(){
            this.$router.push({name: "getCardsByDeck", params: {id: this.$store.state.lastSessionStarted}})
        }
    }

}

</script>

<style scoped>

.result {
    height: 100vh;
    text-align: center;
    padding: 10em;
    height: fit-content;
    display: flex;
    justify-content: center;
}

button{
    font-weight:bold;
    margin:10px;
    
}
.btn-container{
    display:flex;
    flex-direction: row;
    justify-content: center;
}
#score{
    margin-top: 50px;
}

</style>